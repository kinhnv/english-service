using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part4;

public record QuestionPart4ImportInput(
    int OrderIndex,
    string QuestionText,
    string? Explanation,
    IEnumerable<AnswerPart4Input> Answers
);

public record TalkPart4ImportInput(
    string? AudioUrl,
    string TalkText,
    string? Explanation,
    string[] Tags,
    IEnumerable<QuestionPart4ImportInput> Questions
);

public record ImportToeicTalkPart4sResult(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ToeicTalkPart4DetailDto> ImportedTalks
);

public record ImportToeicTalkPart4sCommand(
    IEnumerable<TalkPart4ImportInput> Talks,
    bool SkipErrors
) : ICommand<Result<ImportToeicTalkPart4sResult>>;

public class ImportToeicTalkPart4sHandler(
    IRepository<ToeicTalkPart4> _talkRepo,
    IRepository<Tag> _tagRepo
) : ICommandHandler<ImportToeicTalkPart4sCommand, Result<ImportToeicTalkPart4sResult>>
{
    public async ValueTask<Result<ImportToeicTalkPart4sResult>> Handle(
        ImportToeicTalkPart4sCommand command,
        CancellationToken ct)
    {
        var talks = command.Talks.ToList();
        var errors = new List<ImportError>();

        // First pass: validate structure, within-batch duplicates, tag duplicates
        var seenFingerprints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < talks.Count; i++)
        {
            var item = talks[i];
            var questions = item.Questions.ToList();
            var display = Truncate(item.TalkText, 50);

            var itemErrors = new List<string>();
            if (questions.Count != 3)
                itemErrors.Add("Must have exactly 3 questions");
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

            var key = ToeicTalkPart4.ComputeIdempotencyKey(item.TalkText);
            if (!seenFingerprints.Add(key))
            {
                errors.Add(new ImportError(i, display, "Duplicate talk text in import batch"));
                continue;
            }

            var seenTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dupTags = item.Tags.Where(t => !seenTags.Add(t)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (dupTags.Length > 0)
                errors.Add(new ImportError(i, display, $"Duplicate tag names: {string.Join(", ", dupTags)}"));
        }

        var errorIndices = errors.Select(e => e.Index).ToHashSet();

        // DB duplicate check for valid items
        var candidateKeys = talks
            .Where((_, i) => !errorIndices.Contains(i))
            .Select(t => ToeicTalkPart4.ComputeIdempotencyKey(t.TalkText))
            .Distinct()
            .ToArray();

        if (candidateKeys.Length > 0)
        {
            var existing = await _talkRepo.ListAsync(new ToeicTalkPart4sByIdempotencyKeysSpec(candidateKeys), ct);
            var existingKeys = existing
                .Select(t => t.IdempotencyKey!)
                .ToHashSet();

            for (var i = 0; i < talks.Count; i++)
            {
                if (errorIndices.Contains(i)) continue;
                var item = talks[i];
                if (existingKeys.Contains(ToeicTalkPart4.ComputeIdempotencyKey(item.TalkText)))
                {
                    var display = Truncate(item.TalkText, 50);
                    errors.Add(new ImportError(i, display, "Talk already exists in database"));
                }
            }

            errorIndices = errors.Select(e => e.Index).ToHashSet();
        }

        // Resolve all tag names: find or create
        var allTagNames = talks
            .SelectMany(t => t.Tags)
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

        // Second pass: create talks for valid items
        var importedTalks = new List<ToeicTalkPart4DetailDto>();
        foreach (var (item, i) in talks.Select((t, i) => (t, i)))
        {
            if (errorIndices.Contains(i))
                continue;

            var talk = new ToeicTalkPart4(item.AudioUrl, item.TalkText, item.Explanation);

            foreach (var q in item.Questions)
            {
                var question = new ToeicQuestionPart4(talk.Id, q.OrderIndex, q.QuestionText, q.Explanation);
                foreach (var a in q.Answers)
                    question.Answers.Add(new ToeicPart4Answer(question.Id, a.Text, a.IsCorrect));
                talk.Questions.Add(question);
            }

            var resolvedTags = item.Tags.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (var tagName in resolvedTags)
                talk.ToeicPart4Tags.Add(new ToeicPart4Tag(talk.Id, tagByName[tagName].Id));

            var saved = await _talkRepo.AddAsync(talk, ct);

            importedTalks.Add(ToDetailDto(saved, resolvedTags, tagByName));
        }

        return Result.Success(new ImportToeicTalkPart4sResult(
            importedTalks.Count, errors.Count, errors, importedTalks));
    }

    private static ToeicTalkPart4DetailDto ToDetailDto(
        ToeicTalkPart4 t,
        string[] resolvedTags,
        Dictionary<string, Tag> tagByName)
    {
        return new ToeicTalkPart4DetailDto(
            t.Id.Value,
            t.AudioUrl,
            t.TalkText,
            t.Explanation,
            resolvedTags.Select(tn => new QuestionTagRefDto(tagByName[tn].Id.Value, tn)),
            t.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionPart4WithAnswersDto(
                q.Id.Value, q.OrderIndex, q.QuestionText, q.Explanation,
                q.Answers.Select(a => new ToeicPart4AnswerDto(a.Id.Value, a.Text, a.IsCorrect))
            )),
            []
        );
    }

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
