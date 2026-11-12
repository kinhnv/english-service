namespace EnglishService.Core.UserAggregate;

public class UserToeicPart2QuestionScore : IAggregateRoot
{
    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public ToeicAggregate.ToeicQuestionPart2Id ToeicQuestionPart2Id { get; private set; }
    public int Score { get; private set; } = 0;
    public DateTime UpdatedAt { get; private set; }

    public UserToeicPart2QuestionScore(UserId userId, ToeicAggregate.ToeicQuestionPart2Id toeicQuestionPart2Id)
    {
        UserId = userId;
        ToeicQuestionPart2Id = toeicQuestionPart2Id;
        Score = 0;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void AddScore(bool isCorrect)
    {
        Score += isCorrect ? 1 : -1;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
