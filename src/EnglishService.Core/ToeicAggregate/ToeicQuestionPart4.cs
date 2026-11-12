namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart4 : EntityBase<ToeicQuestionPart4, ToeicQuestionPart4Id>
{
    public ToeicTalkPart4Id ToeicTalkPart4Id { get; private set; }
    public int OrderIndex { get; private set; }
    public string QuestionText { get; private set; } = null!;
    public string? Explanation { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ToeicTalkPart4? Talk { get; private set; }
    public ICollection<ToeicPart4Answer> Answers { get; private set; } = [];

    private ToeicQuestionPart4() { }

    public ToeicQuestionPart4(ToeicTalkPart4Id talkId, int orderIndex, string questionText, string? explanation)
    {
        ToeicTalkPart4Id = talkId;
        OrderIndex = orderIndex;
        QuestionText = questionText;
        Explanation = explanation;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public ToeicQuestionPart4 Update(int orderIndex, string questionText, string? explanation)
    {
        OrderIndex = orderIndex;
        QuestionText = questionText;
        Explanation = explanation;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        return this;
    }
}
