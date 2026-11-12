using EnglishService.Core.Common;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPassagePart6 : EntityBase<ToeicPassagePart6, ToeicPassagePart6Id>, IAggregateRoot
{
    public string? PassageTitle { get; private set; }
    public string PassageText { get; private set; }
    public string? Explanation { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ICollection<ToeicQuestionPart6> Questions { get; private set; } = [];
    public ICollection<ToeicPart6Tag> ToeicPart6Tags { get; private set; } = [];
    public ICollection<ToeicPart6Knowledge> KnowledgeLinks { get; private set; } = [];

    public ToeicPassagePart6(string? passageTitle, string passageText, string? explanation)
    {
        PassageTitle = passageTitle;
        PassageText = passageText;
        Explanation = explanation;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        RecomputeIdempotencyKey();
    }

    public ToeicPassagePart6 Update(string? passageTitle, string passageText, string? explanation)
    {
        PassageTitle = passageTitle;
        PassageText = passageText;
        Explanation = explanation;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        RecomputeIdempotencyKey();
        return this;
    }

    public void RecomputeIdempotencyKey() => IdempotencyKey = ComputeIdempotencyKey(PassageText);

    public static string ComputeIdempotencyKey(string passageText)
        => IdempotencyKeyHasher.Compute(passageText.Trim().ToLowerInvariant());
}
