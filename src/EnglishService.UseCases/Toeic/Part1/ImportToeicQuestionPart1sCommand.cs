using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part1;

public record ImportToeicQuestionPart1Input(
    string ImageUrl,
    string? AudioUrl,
    string? Explanation,
    string[] Tags,
    List<CreateToeicPart1AnswerInput> Answers
);

public record ImportToeicQuestionPart1sCommand(
    List<ImportToeicQuestionPart1Input> Questions,
    bool SkipErrors
) : ICommand<Result<ImportResult>>;

public class ImportToeicQuestionPart1sHandler(
    IRepository<ToeicQuestionPart1> _questionRepo,
    IRepository<Tag> _tagRepo
) : ICommandHandler<ImportToeicQuestionPart1sCommand, Result<ImportResult>>
{
    public async ValueTask<Result<ImportResult>> Handle(
        ImportToeicQuestionPart1sCommand command,
        CancellationToken ct)
    {
        var questions = command.Questions;
        var errors = new List<ImportError>();

        // Compute idempotency keys for the batch, then check DB duplicates via indexed lookup
        var candidateKeys = questions
            .Select(q => ToeicQuestionPart1.ComputeIdempotencyKey(q.ImageUrl, q.AudioUrl))
            .Distinct()
            .ToArray();
        var existing = candidateKeys.Length > 0
            ? await _questionRepo.ListAsync(new ToeicQuestionPart1sByIdempotencyKeysSpec(candidateKeys), ct)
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

            // (a) Check batch duplicate
            var key = ToeicQuestionPart1.ComputeIdempotencyKey(item.ImageUrl, item.AudioUrl);
            if (!batchFingerprints.Add(key))
                reasons.Add("Duplicate (ImageUrl + AudioUrl) in import batch");

            // (b) Check DB duplicate
            if (existingKeys.Contains(key))
                reasons.Add("Question already exists in database");

            // (c) Validate 4 answers, 1 correct
            var answers = item.Answers.ToList();
            if (answers.Count != 4 || answers.Count(a => a.IsCorrect) != 1)
                reasons.Add("Must have exactly 4 answers with exactly 1 correct");

            if (reasons.Count <= 0) continue;

            var display = $"{item.ImageUrl} / {item.AudioUrl ?? string.Empty}";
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
            var entity = new ToeicQuestionPart1(item.ImageUrl, item.AudioUrl, item.Explanation);

            foreach (var input in answers)
                entity.Answers.Add(new ToeicPart1Answer(entity.Id, input.Text, input.IsCorrect));

            var resolvedTags = item.Tags.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (var tagName in resolvedTags)
                entity.ToeicQuestionPart1Tags.Add(new ToeicQuestionPart1Tag(tagByName[tagName].Id));

            await _questionRepo.AddAsync(entity, ct);
            imported++;
        }

        return Result.Success(new ImportResult(imported, errors.Count, errors));
    }
}
