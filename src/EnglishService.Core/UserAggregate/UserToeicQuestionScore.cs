namespace EnglishService.Core.UserAggregate;

public class UserToeicQuestionScore
{
    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public ToeicAggregate.ToeicQuestionPart5Id ToeicQuestionPart5Id { get; private set; }
    public int Score { get; private set; } = 0;
    public DateTime UpdatedAt { get; private set; }

    public UserToeicQuestionScore(UserId userId, ToeicAggregate.ToeicQuestionPart5Id toeicQuestionPart5Id)
    {
        UserId = userId;
        ToeicQuestionPart5Id = toeicQuestionPart5Id;
        Score = 0;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void AddScore(bool isCorrect)
    {
        Score += isCorrect ? 1 : -1;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
