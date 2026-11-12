namespace EnglishService.Core.UserAggregate;

public class UserToeicPart1QuestionScore : IAggregateRoot
{
    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public ToeicAggregate.ToeicQuestionPart1Id ToeicQuestionPart1Id { get; private set; }
    public int Score { get; private set; } = 0;
    public DateTime UpdatedAt { get; private set; }

    public UserToeicPart1QuestionScore(UserId userId, ToeicAggregate.ToeicQuestionPart1Id toeicQuestionPart1Id)
    {
        UserId = userId;
        ToeicQuestionPart1Id = toeicQuestionPart1Id;
        Score = 0;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void AddScore(bool isCorrect)
    {
        Score += isCorrect ? 1 : -1;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
