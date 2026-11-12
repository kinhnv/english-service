namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart7 : EntityBase<ToeicQuestionPart7, ToeicQuestionPart7Id>
{
    public ToeicPassageSetPart7Id ToeicPassageSetPart7Id { get; private set; }
    public int OrderIndex { get; private set; }
    public string QuestionText { get; private set; } = null!;
    public string? Explanation { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ICollection<ToeicPart7Answer> Answers { get; private set; } = [];
    public ToeicPassageSetPart7? PassageSet { get; private set; }

    private ToeicQuestionPart7() { }

    public ToeicQuestionPart7(ToeicPassageSetPart7Id setId, int orderIndex, string questionText, string? explanation)
    {
        ToeicPassageSetPart7Id = setId;
        OrderIndex = orderIndex;
        QuestionText = questionText;
        Explanation = explanation;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public ToeicQuestionPart7 Update(int orderIndex, string questionText, string? explanation)
    {
        OrderIndex = orderIndex;
        QuestionText = questionText;
        Explanation = explanation;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        return this;
    }
}
