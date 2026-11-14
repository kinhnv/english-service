namespace EnglishService.Core.ToeicAggregate;

public class ToeicPassagePart7 : EntityBase<ToeicPassagePart7, ToeicPassagePart7Id>
{
    public ToeicPassageSetPart7Id ToeicPassageSetPart7Id { get; private set; }
    public int OrderIndex { get; private set; }
    public PassagePart7Type PassageType { get; private set; } = null!;
    public string? PassageTitle { get; private set; }
    public string PassageText { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ToeicPassageSetPart7? PassageSet { get; private set; }

    private ToeicPassagePart7() { }

    public ToeicPassagePart7(
        ToeicPassageSetPart7Id setId,
        int orderIndex,
        PassagePart7Type passageType,
        string? passageTitle,
        string passageText)
    {
        ToeicPassageSetPart7Id = setId;
        OrderIndex = orderIndex;
        PassageType = passageType;
        PassageTitle = passageTitle;
        PassageText = passageText;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void Update(int orderIndex, PassagePart7Type passageType, string? passageTitle, string passageText)
    {
        OrderIndex = orderIndex;
        PassageType = passageType;
        PassageTitle = passageTitle;
        PassageText = passageText;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
