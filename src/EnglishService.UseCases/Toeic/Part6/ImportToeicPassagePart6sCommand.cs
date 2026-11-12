using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part6;

public record PassagePart6ImportInput(
    string? PassageTitle,
    string PassageText,
    string? Explanation,
    string[] Tags,
    IEnumerable<QuestionPart6Input> Questions
);

public record ToeicPassagePart6DetailDto(
    int Id,
    string? PassageTitle,
    string PassageText,
    string? Explanation,
    IEnumerable<QuestionTagRefDto> Tags,
    IEnumerable<ToeicQuestionPart6WithAnswersDto> Questions,
    IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics
);

public record ImportToeicPassagePart6sResult(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ToeicPassagePart6DetailDto> ImportedPassages
);

public record ImportToeicPassagePart6sCommand(
    IEnumerable<PassagePart6ImportInput> Passages,
    bool SkipErrors
) : ICommand<Result<ImportToeicPassagePart6sResult>>;

public class ImportToeicPassagePart6sHandler(
    IRepository<ToeicPassagePart6> _passageRepo,
    IRepository<Tag> _tagRepo
) : ICommandHandler<ImportToeicPassagePart6sCommand, Result<ImportToeicPassagePart6sResult>>
{
    public async ValueTask<Result<ImportToeicPassagePart6sResult>> Handle(
        ImportToeicPassagePart6sCommand command,
        CancellationToken ct)
    {
        var passages = command.Passages.ToList();
        var errors = new List<ImportError>();

        // First pass: validate structure, within-batch duplicates, tag duplicates
        var seenFingerprints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < passages.Count; i++)
        {
            var item = passages[i];
            var questions = item.Questions.ToList();
            var display = item.PassageTitle ?? Truncate(item.PassageText, 50);

            var blankCount = 0;
            var idx = 0;
            while ((idx = item.PassageText.IndexOf("_____", idx, StringComparison.Ordinal)) != -1)
            {
                blankCount++;
                idx += 5;
            }

            var itemErrors = new List<string>();
            if (blankCount != 4)
                itemErrors.Add("Passage text must contain exactly 4 \"_____\" placeholders");
            if (questions.Count != 4)
                itemErrors.Add("Must have exactly 4 questions");
            else
            {
                foreach (var (q, qi) in questions.Select((q, i) => (q, i)))
                {
                    var answers = q.Answers.ToList();
                    if (answers.Count != 4)
                        itemErrors.Add($"Question {qi + 1}: must have exactly 4 answers");
                    else if (answers.Count(a => a.IsCorrect) != 1)
                        itemErrors.Add($"Question {qi + 1}: must have exactly 1 correct answer");
                }
            }

            if (itemErrors.Count > 0)
            {
                foreach (var err in itemErrors)
                    errors.Add(new ImportError(i, display, err));
                continue;
            }

            var key = ToeicPassagePart6.ComputeIdempotencyKey(item.PassageText);
            if (!seenFingerprints.Add(key))
            {
                errors.Add(new ImportError(i, display, "Duplicate passage text in import batch"));
                continue;
            }

            var seenTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dupTags = item.Tags.Where(t => !seenTags.Add(t)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (dupTags.Length > 0)
                errors.Add(new ImportError(i, display, $"Duplicate tag names: {string.Join(", ", dupTags)}"));
        }

        var errorIndices = errors.Select(e => e.Index).ToHashSet();

        // DB duplicate check for valid items
        var candidateKeys = passages
            .Where((_, i) => !errorIndices.Contains(i))
            .Select(p => ToeicPassagePart6.ComputeIdempotencyKey(p.PassageText))
            .Distinct()
            .ToArray();

        if (candidateKeys.Length > 0)
        {
            var existing = await _passageRepo.ListAsync(new ToeicPassagePart6sByIdempotencyKeysSpec(candidateKeys), ct);
            var existingKeys = existing
                .Select(p => p.IdempotencyKey!)
                .ToHashSet();

            for (var i = 0; i < passages.Count; i++)
            {
                if (errorIndices.Contains(i)) continue;
                var item = passages[i];
                if (existingKeys.Contains(ToeicPassagePart6.ComputeIdempotencyKey(item.PassageText)))
                {
                    var display = item.PassageTitle ?? Truncate(item.PassageText, 50);
                    errors.Add(new ImportError(i, display, "Passage already exists in database"));
                }
            }

            errorIndices = errors.Select(e => e.Index).ToHashSet();
        }

        // Resolve all tag names: find or create
        var allTagNames = passages
            .SelectMany(p => p.Tags)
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

        // Second pass: create passages for valid items
        var importedPassages = new List<ToeicPassagePart6DetailDto>();
        foreach (var (item, i) in passages.Select((p, i) => (p, i)))
        {
            if (errorIndices.Contains(i))
                continue;

            var passage = new ToeicPassagePart6(item.PassageTitle, item.PassageText, item.Explanation);

            foreach (var q in item.Questions)
            {
                var question = new ToeicQuestionPart6(passage.Id, q.OrderIndex, q.Explanation);
                foreach (var a in q.Answers)
                    question.Answers.Add(new ToeicPart6Answer(question.Id, a.Text, a.IsCorrect));
                passage.Questions.Add(question);
            }

            var resolvedTags = item.Tags.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (var tagName in resolvedTags)
                passage.ToeicPart6Tags.Add(new ToeicPart6Tag(passage.Id, tagByName[tagName].Id));

            var saved = await _passageRepo.AddAsync(passage, ct);

            importedPassages.Add(ToDetailDto(saved, resolvedTags, tagByName));
        }

        return Result.Success(new ImportToeicPassagePart6sResult(
            importedPassages.Count, errors.Count, errors, importedPassages));
    }

    private static ToeicPassagePart6DetailDto ToDetailDto(
        ToeicPassagePart6 p,
        string[] resolvedTags,
        Dictionary<string, Tag> tagByName)
    {
        return new ToeicPassagePart6DetailDto(
            p.Id.Value,
            p.PassageTitle,
            p.PassageText,
            p.Explanation,
            resolvedTags.Select(tn => new QuestionTagRefDto(tagByName[tn].Id.Value, tn)),
            p.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionPart6WithAnswersDto(
                q.Id.Value, q.OrderIndex, q.Explanation,
                q.Answers.Select(a => new ToeicPart6AnswerDto(a.Id.Value, a.Text, a.IsCorrect))
            )),
            p.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))
        );
    }

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
