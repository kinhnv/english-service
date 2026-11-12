using EnglishService.Core.Common;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicConversationPart3 : EntityBase<ToeicConversationPart3, ToeicConversationPart3Id>, IAggregateRoot
{
    public string? AudioUrl { get; private set; }
    public string ConversationText { get; private set; }
    public string? Explanation { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ICollection<ToeicQuestionPart3> Questions { get; private set; } = [];
    public ICollection<ToeicPart3Tag> ToeicPart3Tags { get; private set; } = [];
    public ICollection<ToeicPart3Knowledge> KnowledgeLinks { get; private set; } = [];

    public ToeicConversationPart3(string? audioUrl, string conversationText, string? explanation)
    {
        AudioUrl = audioUrl;
        ConversationText = conversationText;
        Explanation = explanation;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        RecomputeIdempotencyKey();
    }

    public ToeicConversationPart3 Update(string? audioUrl, string conversationText, string? explanation)
    {
        AudioUrl = audioUrl;
        ConversationText = conversationText;
        Explanation = explanation;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        RecomputeIdempotencyKey();
        return this;
    }

    public void RecomputeIdempotencyKey() => IdempotencyKey = ComputeIdempotencyKey(ConversationText);

    public static string ComputeIdempotencyKey(string conversationText)
        => IdempotencyKeyHasher.Compute(conversationText.Trim().ToLowerInvariant());
}
