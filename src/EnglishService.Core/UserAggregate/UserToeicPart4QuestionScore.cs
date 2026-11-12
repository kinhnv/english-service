namespace EnglishService.Core.UserAggregate;

public class UserToeicPart4QuestionScore : IAggregateRoot
{
    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public ToeicAggregate.ToeicQuestionPart4Id ToeicQuestionPart4Id { get; private set; }
    public int Score { get; private set; } = 0;
    public DateTime UpdatedAt { get; private set; }

    private UserToeicPart4QuestionScore() { }

    public UserToeicPart4QuestionScore(UserId userId, ToeicAggregate.ToeicQuestionPart4Id questionId)
    {
        UserId = userId;
        ToeicQuestionPart4Id = questionId;
        Score = 0;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void AddScore(bool isCorrect)
    {
        Score += isCorrect ? 1 : -1;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
