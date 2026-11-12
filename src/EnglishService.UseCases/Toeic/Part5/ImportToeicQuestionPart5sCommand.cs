using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part5;

public record ImportQuestionItem(string Text, string? Explanation, string[] Tags, IEnumerable<AnswerInput> Answers);
public record ImportError(int Index, string Text, string Reason);
public record ImportedToeicQuestionPart5Item(int Id, string Text, string? Explanation, string[] Tags, IEnumerable<AnswerInput> Answers);

public record ImportToeicQuestionPart5sCommand(
    IEnumerable<ImportQuestionItem> Questions,
    bool SkipErrors
) : ICommand<Result<ImportToeicQuestionPart5sResult>>;

public record ImportToeicQuestionPart5sResult(int Imported, int Skipped, IEnumerable<ImportError> Errors, IEnumerable<ImportedToeicQuestionPart5Item> ImportedQuestions);

public class ImportToeicQuestionPart5sHandler(
    IRepository<ToeicQuestionPart5> _questionRepo,
    IRepository<ToeicQuestionPart5Tag> _tagAssocRepo,
    IRepository<Tag> _tagRepo
) : ICommandHandler<ImportToeicQuestionPart5sCommand, Result<ImportToeicQuestionPart5sResult>>
{
    public async ValueTask<Result<ImportToeicQuestionPart5sResult>> Handle(
        ImportToeicQuestionPart5sCommand command,
        CancellationToken ct)
    {
        var questions = command.Questions.ToList();
        var errors = new List<ImportError>();

        // First pass: validate answers, within-batch duplicates, per-question tag duplicates
        var seenFingerprints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < questions.Count; i++)
        {
            var item = questions[i];
            var answers = item.Answers.ToList();

            if (answers.Count != 4 || answers.Count(a => a.IsCorrect) != 1)
                errors.Add(new ImportError(i, item.Text, "Must have exactly 4 answers with exactly 1 correct"));
            else if (!seenFingerprints.Add(ToeicQuestionPart5.ComputeIdempotencyKey(item.Text, answers.Select(a => a.Text))))
                errors.Add(new ImportError(i, item.Text, "Duplicate question (text + answers) in import batch"));

            var seenTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dupTags = item.Tags.Where(t => !seenTags.Add(t)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (dupTags.Length > 0)
                errors.Add(new ImportError(i, item.Text, $"Duplicate tag names: {string.Join(", ", dupTags)}"));
        }

        var errorIndices = errors.Select(e => e.Index).ToHashSet();

        // Check DB duplicates for valid items
        var candidateKeys = questions
            .Where((_, i) => !errorIndices.Contains(i))
            .Select(q => ToeicQuestionPart5.ComputeIdempotencyKey(q.Text, q.Answers.Select(a => a.Text)))
            .Distinct()
            .ToArray();

        if (candidateKeys.Length > 0)
        {
            var existing = await _questionRepo.ListAsync(new ToeicQuestionPart5sByIdempotencyKeysSpec(candidateKeys), ct);
            var existingKeys = existing
                .Select(q => q.IdempotencyKey!)
                .ToHashSet();

            for (var i = 0; i < questions.Count; i++)
            {
                if (errorIndices.Contains(i)) continue;
                var key = ToeicQuestionPart5.ComputeIdempotencyKey(questions[i].Text, questions[i].Answers.Select(a => a.Text));
                if (existingKeys.Contains(key))
                    errors.Add(new ImportError(i, questions[i].Text, "Question already exists in database"));
            }

            errorIndices = errors.Select(e => e.Index).ToHashSet();
        }

        // Resolve all tag names across items: auto-create missing tags
        var allTagNames = questions
            .SelectMany(q => q.Tags)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var existingTags = await _tagRepo.ListAsync(ct);
        var tagByName = new Dictionary<string, Tag>(StringComparer.OrdinalIgnoreCase);
        foreach (var tag in existingTags)
            tagByName[tag.Name] = tag;

        foreach (var tagName in allTagNames)
        {
            if (!tagByName.ContainsKey(tagName))
            {
                var newTag = new Tag(tagName);
                await _tagRepo.AddAsync(newTag, ct);
                tagByName[tagName] = newTag;
            }
        }

        // Second pass: create questions for valid items
        var importedQuestions = new List<ImportedToeicQuestionPart5Item>();
        foreach (var (item, index) in questions.Select((q, i) => (q, i)))
        {
            if (errorIndices.Contains(index))
                continue;

            var answers = item.Answers.ToList();

            var question = new ToeicQuestionPart5(item.Text, item.Explanation);

            foreach (var answer in answers)
                question.Answers.Add(new ToeicAnswer(question.Id, answer.Text, answer.IsCorrect));

            question.RecomputeIdempotencyKey(answers.Select(a => a.Text));

            var saved = await _questionRepo.AddAsync(question, ct);

            var resolvedTags = item.Tags.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (var tagName in resolvedTags)
            {
                var tag = tagByName[tagName];
                await _tagAssocRepo.AddAsync(new ToeicQuestionPart5Tag(saved.Id, tag.Id), ct);
            }

            importedQuestions.Add(new ImportedToeicQuestionPart5Item(
                saved.Id.Value, item.Text, item.Explanation, resolvedTags, answers));
        }

        return Result.Success(new ImportToeicQuestionPart5sResult(importedQuestions.Count, errors.Count, errors, importedQuestions));
    }
}
