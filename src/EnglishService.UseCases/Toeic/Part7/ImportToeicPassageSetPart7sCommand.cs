using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part7;

public record PassageSetPart7ImportInput(
    IEnumerable<PassagePart7Input> Passages,
    string? Explanation,
    string[] Tags,
    IEnumerable<QuestionPart7Input> Questions
);

public record ImportToeicPassageSetPart7sResult(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ToeicPassageSetPart7DetailDto> ImportedSets
);

public record ImportToeicPassageSetPart7sCommand(
    IEnumerable<PassageSetPart7ImportInput> Sets,
    bool SkipErrors
) : ICommand<Result<ImportToeicPassageSetPart7sResult>>;

public class ImportToeicPassageSetPart7sHandler(
    IRepository<ToeicPassageSetPart7> _setRepo,
    IRepository<Tag> _tagRepo
) : ICommandHandler<ImportToeicPassageSetPart7sCommand, Result<ImportToeicPassageSetPart7sResult>>
{
    public async ValueTask<Result<ImportToeicPassageSetPart7sResult>> Handle(
        ImportToeicPassageSetPart7sCommand command,
        CancellationToken ct)
    {
        var sets = command.Sets.ToList();
        var errors = new List<ImportError>();

        // Pass 1: validate structure, within-batch fingerprint dedup, tag dedup
        var seenFingerprints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < sets.Count; i++)
        {
            var item = sets[i];
            var passages = item.Passages.ToList();
            var questions = item.Questions.ToList();
            var display = passages.FirstOrDefault()?.PassageTitle
                ?? Truncate(passages.FirstOrDefault()?.PassageText ?? "", 50);

            var itemErrors = new List<string>();

            var passageCount = passages.Count;
            if (passageCount is 1)
            {
                if (questions.Count is not (2 or 3 or 4))
                    itemErrors.Add("PassageCount=1 requires 2, 3, or 4 questions.");
            }
            else if (passageCount is 2 or 3)
            {
                if (questions.Count != 5)
                    itemErrors.Add("PassageCount=2 or 3 requires exactly 5 questions.");
            }
            else
            {
                itemErrors.Add("PassageCount must be 1, 2, or 3.");
            }

            foreach (var (q, qi) in questions.Select((q, qi) => (q, qi)))
            {
                var answers = q.Answers.ToList();
                if (answers.Count != 4)
                    itemErrors.Add($"Question {qi + 1}: must have exactly 4 answers");
                else if (answers.Count(a => a.IsCorrect) != 1)
                    itemErrors.Add($"Question {qi + 1}: must have exactly 1 correct answer");
            }

            foreach (var p in passages)
            {
                if (!TryParsePassageType(p.PassageType, out _))
                    itemErrors.Add($"Unrecognized PassageType: {p.PassageType}");
            }

            if (itemErrors.Count > 0)
            {
                foreach (var err in itemErrors)
                    errors.Add(new ImportError(i, display, err));
                continue;
            }

            var key = ToeicPassageSetPart7.ComputeIdempotencyKey(passages.Select(p => (p.OrderIndex, p.PassageText)));
            if (!seenFingerprints.Add(key))
            {
                errors.Add(new ImportError(i, display, "Duplicate passage set in import batch"));
                continue;
            }

            var seenTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dupTags = item.Tags.Where(t => !seenTags.Add(t)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (dupTags.Length > 0)
                errors.Add(new ImportError(i, display, $"Duplicate tag names: {string.Join(", ", dupTags)}"));
        }

        var errorIndices = errors.Select(e => e.Index).ToHashSet();

        // Layer 2: DB duplicate check via idempotency key
        var candidateKeys = sets
            .Where((_, i) => !errorIndices.Contains(i))
            .Select(s => ToeicPassageSetPart7.ComputeIdempotencyKey(s.Passages.Select(p => (p.OrderIndex, p.PassageText))))
            .Distinct()
            .ToArray();

        if (candidateKeys.Length > 0)
        {
            var existing = await _setRepo.ListAsync(new ToeicPassageSetPart7sByIdempotencyKeysSpec(candidateKeys), ct);
            var existingKeys = existing
                .Select(s => s.IdempotencyKey!)
                .ToHashSet();

            for (var i = 0; i < sets.Count; i++)
            {
                if (errorIndices.Contains(i)) continue;
                var item = sets[i];
                var key = ToeicPassageSetPart7.ComputeIdempotencyKey(item.Passages.Select(p => (p.OrderIndex, p.PassageText)));
                if (existingKeys.Contains(key))
                {
                    var display = item.Passages.FirstOrDefault()?.PassageTitle
                        ?? Truncate(item.Passages.FirstOrDefault()?.PassageText ?? "", 50);
                    errors.Add(new ImportError(i, display, "Passage set already exists in database"));
                }
            }

            errorIndices = errors.Select(e => e.Index).ToHashSet();
        }

        // Resolve all tag names: find or create
        var allTagNames = sets
            .SelectMany(s => s.Tags)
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

        // Pass 2: persist valid sets
        var importedSets = new List<ToeicPassageSetPart7DetailDto>();
        foreach (var (item, i) in sets.Select((s, i) => (s, i)))
        {
            if (errorIndices.Contains(i)) continue;

            var passages = item.Passages.ToList();
            var set = new ToeicPassageSetPart7(passages.Count, item.Explanation);

            foreach (var p in passages)
            {
                TryParsePassageType(p.PassageType, out var passageType);
                set.Passages.Add(new ToeicPassagePart7(set.Id, p.OrderIndex, passageType!, p.PassageTitle, p.PassageText));
            }

            set.RecomputeIdempotencyKey();

            foreach (var q in item.Questions)
            {
                var question = new ToeicQuestionPart7(set.Id, q.OrderIndex, q.QuestionText, q.Explanation);
                foreach (var a in q.Answers)
                    question.Answers.Add(new ToeicPart7Answer(question.Id, a.Text, a.IsCorrect));
                set.Questions.Add(question);
            }

            var resolvedTags = item.Tags.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (var tagName in resolvedTags)
                set.ToeicPart7Tags.Add(new ToeicPart7Tag(set.Id, tagByName[tagName].Id));

            var saved = await _setRepo.AddAsync(set, ct);
            importedSets.Add(ToDetailDto(saved, resolvedTags, tagByName));
        }

        return Result.Success(new ImportToeicPassageSetPart7sResult(
            importedSets.Count, errors.Count, errors, importedSets));
    }

    private static bool TryParsePassageType(string value, out PassagePart7Type? type)
    {
        if (PassagePart7Type.TryFromName(value, true, out var pt))
        {
            type = pt;
            return true;
        }
        if (int.TryParse(value, out var pv) && PassagePart7Type.TryFromValue(pv, out var ptv))
        {
            type = ptv;
            return true;
        }
        type = null;
        return false;
    }

    private static ToeicPassageSetPart7DetailDto ToDetailDto(
        ToeicPassageSetPart7 s,
        string[] resolvedTags,
        Dictionary<string, Tag> tagByName)
    {
        return new ToeicPassageSetPart7DetailDto(
            s.Id.Value,
            s.PassageCount,
            s.Explanation,
            resolvedTags.Select(tn => new QuestionTagRefDto(tagByName[tn].Id.Value, tn)),
            s.Passages.OrderBy(p => p.OrderIndex).Select(p => new ToeicPassagePart7Dto(
                p.Id.Value, p.OrderIndex, p.PassageType.Name, p.PassageTitle, p.PassageText)),
            s.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionPart7WithAnswersDto(
                q.Id.Value, q.OrderIndex, q.QuestionText, q.Explanation,
                q.Answers.Select(a => new ToeicPart7AnswerDto(a.Id.Value, a.Text, a.IsCorrect)))),
            []
        );
    }

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
