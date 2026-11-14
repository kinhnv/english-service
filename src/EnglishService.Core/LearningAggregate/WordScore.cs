using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.Core.LearningAggregate;

/// <summary>
/// Practice score of one user for one dictionary word (English learning PWA). Clients send deltas (+1 right, -1 wrong),
/// so practice on several devices adds up. <see cref="UserId"/> is the shared user id from the BFF's X-User-Id; there is
/// no user replica (nothing here needs more than the id).
/// </summary>
public class WordScore
{
  public int UserId { get; private set; }
  public DictionaryWordId WordId { get; private set; }
  public int Score { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  private WordScore() { }

  public WordScore(int userId, DictionaryWordId wordId)
  {
    UserId = userId;
    WordId = wordId;
  }

  public void Add(int delta, DateTime now)
  {
    Score += delta;
    UpdatedAt = now;
  }
}

/// <summary>A sync batch already applied. The client retries with the same id when it lost the answer, so a delta
/// is never counted twice.</summary>
public class ScoreSyncBatch
{
  public Guid Id { get; private set; }
  public int UserId { get; private set; }
  public DateTime CreatedAt { get; private set; }

  private ScoreSyncBatch() { }

  public ScoreSyncBatch(Guid id, int userId, DateTime createdAt)
  {
    Id = id;
    UserId = userId;
    CreatedAt = createdAt;
  }
}
