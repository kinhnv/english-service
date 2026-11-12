using EnglishService.Core.Common;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPassageSetPart7 : EntityBase<ToeicPassageSetPart7, ToeicPassageSetPart7Id>, IAggregateRoot
{
    public int PassageCount { get; private set; }
    public string? Explanation { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ICollection<ToeicPassagePart7> Passages { get; private set; } = [];
    public ICollection<ToeicQuestionPart7> Questions { get; private set; } = [];
    public ICollection<ToeicPart7Tag> ToeicPart7Tags { get; private set; } = [];
    public ICollection<ToeicPart7Knowledge> KnowledgeLinks { get; private set; } = [];

    public ToeicPassageSetPart7(int passageCount, string? explanation)
    {
        PassageCount = passageCount;
        Explanation = explanation;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public ToeicPassageSetPart7 Update(int passageCount, string? explanation)
    {
        PassageCount = passageCount;
        Explanation = explanation;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        return this;
    }

    public void RecomputeIdempotencyKey()
        => IdempotencyKey = ComputeIdempotencyKey(Passages.Select(p => (p.OrderIndex, p.PassageText)));

    public static string ComputeIdempotencyKey(IEnumerable<(int OrderIndex, string PassageText)> passages)
        => IdempotencyKeyHasher.Compute(string.Join("|",
            passages.OrderBy(p => p.OrderIndex).Select(p => p.PassageText.Trim().ToLowerInvariant())));
}
