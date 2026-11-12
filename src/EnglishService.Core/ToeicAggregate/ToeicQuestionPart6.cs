namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart6 : EntityBase<ToeicQuestionPart6, ToeicQuestionPart6Id>
{
    public ToeicPassagePart6Id ToeicPassagePart6Id { get; private set; }
    public int OrderIndex { get; private set; }
    public string? Explanation { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ICollection<ToeicPart6Answer> Answers { get; private set; } = [];
    public ToeicPassagePart6? Passage { get; private set; }

    // EF Core constructor binding requires param names matching property names
    private ToeicQuestionPart6() { }

    public ToeicQuestionPart6(ToeicPassagePart6Id toeicPassagePart6Id, int orderIndex, string? explanation)
    {
        ToeicPassagePart6Id = toeicPassagePart6Id;
        OrderIndex = orderIndex;
        Explanation = explanation;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public ToeicQuestionPart6 Update(int orderIndex, string? explanation)
    {
        OrderIndex = orderIndex;
        Explanation = explanation;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        return this;
    }
}
