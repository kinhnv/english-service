namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart3 : EntityBase<ToeicQuestionPart3, ToeicQuestionPart3Id>
{
    public ToeicConversationPart3Id ToeicConversationPart3Id { get; private set; }
    public int OrderIndex { get; private set; }
    public string QuestionText { get; private set; } = null!;
    public string? Explanation { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ToeicConversationPart3? Conversation { get; private set; }
    public ICollection<ToeicPart3Answer> Answers { get; private set; } = [];

    private ToeicQuestionPart3() { }

    public ToeicQuestionPart3(ToeicConversationPart3Id conversationId, int orderIndex, string questionText, string? explanation)
    {
        ToeicConversationPart3Id = conversationId;
        OrderIndex = orderIndex;
        QuestionText = questionText;
        Explanation = explanation;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public ToeicQuestionPart3 Update(int orderIndex, string questionText, string? explanation)
    {
        OrderIndex = orderIndex;
        QuestionText = questionText;
        Explanation = explanation;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        return this;
    }
}
