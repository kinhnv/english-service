namespace EnglishService.Core.UserAggregate;

public class UserToeicPart6QuestionScore : IAggregateRoot
{
    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public ToeicAggregate.ToeicQuestionPart6Id ToeicQuestionPart6Id { get; private set; }
    public int Score { get; private set; } = 0;
    public DateTime UpdatedAt { get; private set; }

    public UserToeicPart6QuestionScore(UserId userId, ToeicAggregate.ToeicQuestionPart6Id toeicQuestionPart6Id)
    {
        UserId = userId;
        ToeicQuestionPart6Id = toeicQuestionPart6Id;
        Score = 0;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void AddScore(bool isCorrect)
    {
        Score += isCorrect ? 1 : -1;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
