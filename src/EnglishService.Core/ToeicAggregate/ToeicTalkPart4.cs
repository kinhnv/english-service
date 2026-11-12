using EnglishService.Core.Common;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicTalkPart4 : EntityBase<ToeicTalkPart4, ToeicTalkPart4Id>, IAggregateRoot
{
    public string? AudioUrl { get; private set; }
    public string TalkText { get; private set; }
    public string? Explanation { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ICollection<ToeicQuestionPart4> Questions { get; private set; } = [];
    public ICollection<ToeicPart4Tag> ToeicPart4Tags { get; private set; } = [];
    public ICollection<ToeicPart4Knowledge> KnowledgeLinks { get; private set; } = [];

    public ToeicTalkPart4(string? audioUrl, string talkText, string? explanation)
    {
        AudioUrl = audioUrl;
        TalkText = talkText;
        Explanation = explanation;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        RecomputeIdempotencyKey();
    }

    public ToeicTalkPart4 Update(string? audioUrl, string talkText, string? explanation)
    {
        AudioUrl = audioUrl;
        TalkText = talkText;
        Explanation = explanation;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        RecomputeIdempotencyKey();
        return this;
    }

    public void RecomputeIdempotencyKey() => IdempotencyKey = ComputeIdempotencyKey(TalkText);

    public static string ComputeIdempotencyKey(string talkText)
        => IdempotencyKeyHasher.Compute(talkText.Trim().ToLowerInvariant());
}
