namespace EnglishService.Core.UserAggregate;

public class UserToeicPart3QuestionScore : IAggregateRoot
{
    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public ToeicAggregate.ToeicQuestionPart3Id ToeicQuestionPart3Id { get; private set; }
    public int Score { get; private set; } = 0;
    public DateTime UpdatedAt { get; private set; }

    private UserToeicPart3QuestionScore() { }

    public UserToeicPart3QuestionScore(UserId userId, ToeicAggregate.ToeicQuestionPart3Id questionId)
    {
        UserId = userId;
        ToeicQuestionPart3Id = questionId;
        Score = 0;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void AddScore(bool isCorrect)
    {
        Score += isCorrect ? 1 : -1;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
