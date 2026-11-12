namespace EnglishService.Core.UserAggregate;

public class UserDictionaryWordScore
{
    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public DictionaryWordAggregate.DictionaryWordId DictionaryWordId { get; private set; }
    public int Score { get; private set; } = 0;
    public DateTime UpdatedAt { get; private set; }

    public UserDictionaryWordScore(UserId userId, DictionaryWordAggregate.DictionaryWordId dictionaryWordId)
    {
        UserId = userId;
        DictionaryWordId = dictionaryWordId;
        Score = 0;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public void UpdateScore(int delta)
    {
        Score = Math.Max(0, Score + delta);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }
}
