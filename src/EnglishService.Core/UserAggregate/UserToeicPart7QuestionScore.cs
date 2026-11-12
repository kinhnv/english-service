namespace EnglishService.Core.UserAggregate;

public class UserToeicPart7QuestionScore : IAggregateRoot
{
    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public ToeicAggregate.ToeicQuestionPart7Id ToeicQuestionPart7Id { get; private set; }
    public int Score { get; private set; } = 0;
    public DateTime UpdatedAt { get; private set; }

    public UserToeicPart7QuestionScore(UserId userId, ToeicAggregate.ToeicQuestionPart7Id toeicQuestionPart7Id)
    {
        UserId = userId;
        ToeicQuestionPart7Id = toeicQuestionPart7Id;
        Score = 0;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void AddScore(bool isCorrect)
    {
        Score += isCorrect ? 1 : -1;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
