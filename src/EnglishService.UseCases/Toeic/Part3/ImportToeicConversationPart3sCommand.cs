using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part3;

public record AnswerPart3ImportInput(string Text, bool IsCorrect);

public record QuestionPart3ImportInput(
    int OrderIndex,
    string QuestionText,
    string? Explanation,
    IEnumerable<AnswerPart3ImportInput> Answers
);

public record ConversationPart3ImportInput(
    string? AudioUrl,
    string ConversationText,
    string? Explanation,
    string[] Tags,
    IEnumerable<QuestionPart3ImportInput> Questions
);

public record ImportToeicConversationPart3sResult(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ToeicConversationPart3DetailDto> ImportedConversations
);

public record ImportToeicConversationPart3sCommand(
    IEnumerable<ConversationPart3ImportInput> Conversations,
    bool SkipErrors
) : ICommand<Result<ImportToeicConversationPart3sResult>>;

public class ImportToeicConversationPart3sHandler(
    IRepository<ToeicConversationPart3> _conversationRepo,
    IRepository<Tag> _tagRepo
) : ICommandHandler<ImportToeicConversationPart3sCommand, Result<ImportToeicConversationPart3sResult>>
{
    public async ValueTask<Result<ImportToeicConversationPart3sResult>> Handle(
        ImportToeicConversationPart3sCommand command,
        CancellationToken ct)
    {
        var conversations = command.Conversations.ToList();
        var errors = new List<ImportError>();

        // First pass: validate structure, within-batch duplicates, tag duplicates
        var seenFingerprints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < conversations.Count; i++)
        {
            var item = conversations[i];
            var questions = item.Questions.ToList();
            var display = Truncate(item.ConversationText, 50);

            var itemErrors = new List<string>();
            if (questions.Count == 0)
                itemErrors.Add("Must have at least 1 question");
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

            var key = ToeicConversationPart3.ComputeIdempotencyKey(item.ConversationText);
            if (!seenFingerprints.Add(key))
            {
                errors.Add(new ImportError(i, display, "Duplicate conversation text in import batch"));
                continue;
            }

            var seenTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dupTags = item.Tags.Where(t => !seenTags.Add(t)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (dupTags.Length > 0)
                errors.Add(new ImportError(i, display, $"Duplicate tag names: {string.Join(", ", dupTags)}"));
        }

        var errorIndices = errors.Select(e => e.Index).ToHashSet();

        // DB duplicate check for valid items
        var candidateKeys = conversations
            .Where((_, i) => !errorIndices.Contains(i))
            .Select(c => ToeicConversationPart3.ComputeIdempotencyKey(c.ConversationText))
            .Distinct()
            .ToArray();

        if (candidateKeys.Length > 0)
        {
            var existing = await _conversationRepo.ListAsync(new ToeicConversationPart3sByIdempotencyKeysSpec(candidateKeys), ct);
            var existingKeys = existing
                .Select(c => c.IdempotencyKey!)
                .ToHashSet();

            for (var i = 0; i < conversations.Count; i++)
            {
                if (errorIndices.Contains(i)) continue;
                var item = conversations[i];
                if (existingKeys.Contains(ToeicConversationPart3.ComputeIdempotencyKey(item.ConversationText)))
                {
                    var display = Truncate(item.ConversationText, 50);
                    errors.Add(new ImportError(i, display, "Conversation already exists in database"));
                }
            }

            errorIndices = errors.Select(e => e.Index).ToHashSet();
        }

        // Resolve all tag names: find or create
        var allTagNames = conversations
            .SelectMany(c => c.Tags)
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

        // Second pass: create conversations for valid items
        var importedConversations = new List<ToeicConversationPart3DetailDto>();
        foreach (var (item, i) in conversations.Select((c, i) => (c, i)))
        {
            if (errorIndices.Contains(i))
                continue;

            var conversation = new ToeicConversationPart3(item.AudioUrl, item.ConversationText, item.Explanation);

            foreach (var q in item.Questions)
            {
                var question = new ToeicQuestionPart3(conversation.Id, q.OrderIndex, q.QuestionText, q.Explanation);
                foreach (var a in q.Answers)
                    question.Answers.Add(new ToeicPart3Answer(question.Id, a.Text, a.IsCorrect));
                conversation.Questions.Add(question);
            }

            var resolvedTags = item.Tags.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (var tagName in resolvedTags)
                conversation.ToeicPart3Tags.Add(new ToeicPart3Tag(conversation.Id, tagByName[tagName].Id));

            var saved = await _conversationRepo.AddAsync(conversation, ct);

            var tagDtos = resolvedTags.Select(tagName => new QuestionTagRefDto(tagByName[tagName].Id.Value, tagByName[tagName].Name)).ToList();
            importedConversations.Add(ToDetailDto(saved, tagDtos));
        }

        return Result.Success(new ImportToeicConversationPart3sResult(
            importedConversations.Count, errors.Count, errors, importedConversations));
    }

    private static ToeicConversationPart3DetailDto ToDetailDto(ToeicConversationPart3 c, IEnumerable<QuestionTagRefDto> tags)
    {
        return new ToeicConversationPart3DetailDto(
            c.Id.Value,
            c.AudioUrl,
            c.ConversationText,
            c.Explanation,
            tags,
            [],
            c.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicPart3QuestionDto(
                q.Id.Value, q.OrderIndex, q.QuestionText, q.Explanation,
                q.Answers.Select(a => new ToeicPart3AnswerDto(a.Id.Value, a.Text, a.IsCorrect))
            ))
        );
    }

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
