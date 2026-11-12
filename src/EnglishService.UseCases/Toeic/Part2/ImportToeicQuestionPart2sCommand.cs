using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part2;

public record ImportToeicPart2AnswerDto(
    string Text,
    bool IsCorrect
);

public record ImportToeicPart2QuestionDto(
    string? AudioUrl,
    string QuestionText,
    string? Explanation,
    IEnumerable<string> Tags,
    IEnumerable<ImportToeicPart2AnswerDto> Answers
);

public record ImportToeicQuestionPart2sCommand(
    IEnumerable<ImportToeicPart2QuestionDto> Questions,
    bool SkipErrors
) : ICommand<Result<ImportResult>>;

public class ImportToeicQuestionPart2sHandler(
    IRepository<ToeicQuestionPart2> _questionRepo,
    IRepository<Tag> _tagRepo
) : ICommandHandler<ImportToeicQuestionPart2sCommand, Result<ImportResult>>
{
    public async ValueTask<Result<ImportResult>> Handle(
        ImportToeicQuestionPart2sCommand command,
        CancellationToken ct)
    {
        var questions = command.Questions.ToList();
        var errors = new List<ImportError>();

        // Compute idempotency keys for the batch, then check DB duplicates via indexed lookup
        var candidateKeys = questions
            .Select(q => ToeicQuestionPart2.ComputeIdempotencyKey(q.QuestionText, q.Answers.Select(a => a.Text)))
            .Distinct()
            .ToArray();
        var existing = candidateKeys.Length > 0
            ? await _questionRepo.ListAsync(new ToeicQuestionPart2sByIdempotencyKeysSpec(candidateKeys), ct)
            : [];
        var existingKeys = existing
            .Select(q => q.IdempotencyKey!)
            .ToHashSet();

        // First pass: validate duplicates and answers
        var batchFingerprints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < questions.Count; i++)
        {
            var item = questions[i];
            var reasons = new List<string>();

            var answers = item.Answers.ToList();

            // (a) Check batch duplicate
            var key = ToeicQuestionPart2.ComputeIdempotencyKey(item.QuestionText, answers.Select(a => a.Text));
            if (!batchFingerprints.Add(key))
                reasons.Add("Duplicate (QuestionText + Answers) in import batch");

            // (b) Check DB duplicate
            if (existingKeys.Contains(key))
                reasons.Add("Question already exists in database");

            // (c) Validate 3 answers, 1 correct
            if (answers.Count != 3 || answers.Count(a => a.IsCorrect) != 1)
                reasons.Add("Must have exactly 3 answers with exactly 1 correct");

            if (reasons.Count <= 0) continue;

            var display = $"{item.QuestionText} / {item.AudioUrl ?? string.Empty}";
            errors.Add(new ImportError(i, display, string.Join("; ", reasons)));
        }

        var errorIndices = errors.Select(e => e.Index).ToHashSet();

        // Resolve all tag names: auto-create missing tags
        var allTagNames = questions
            .Where((_, i) => !errorIndices.Contains(i))
            .SelectMany(q => q.Tags)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var tagByName = new Dictionary<string, Tag>(StringComparer.OrdinalIgnoreCase);
        if (allTagNames.Length > 0)
        {
            var existingTags = await _tagRepo.ListAsync(ct);
            foreach (var tag in existingTags)
                tagByName[tag.Name] = tag;

            foreach (var tagName in allTagNames)
            {
                if (tagByName.ContainsKey(tagName)) continue;
                var newTag = new Tag(tagName);
                await _tagRepo.AddAsync(newTag, ct);
                tagByName[tagName] = newTag;
            }
        }

        // Second pass: create entities for valid items
        var imported = 0;
        foreach (var (item, index) in questions.Select((q, i) => (q, i)))
        {
            if (errorIndices.Contains(index))
                continue;

            var answers = item.Answers.ToList();
            var entity = new ToeicQuestionPart2(item.AudioUrl, item.QuestionText, item.Explanation);

            foreach (var input in answers)
                entity.Answers.Add(new ToeicPart2Answer(entity.Id, input.Text, input.IsCorrect));

            entity.RecomputeIdempotencyKey();

            var resolvedTags = item.Tags.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (var tagName in resolvedTags)
                entity.ToeicQuestionPart2Tags.Add(new ToeicQuestionPart2Tag(tagByName[tagName].Id));

            await _questionRepo.AddAsync(entity, ct);
            imported++;
        }

        return Result.Success(new ImportResult(imported, errors.Count, errors));
    }
}
