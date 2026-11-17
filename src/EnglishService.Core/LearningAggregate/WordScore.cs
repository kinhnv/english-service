using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.ToeicAggregate;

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

/// <summary>Practice score of one user for one TOEIC question (parts 5–7 in the learning PWA), same rules as
/// <see cref="WordScore"/>. Question ids are stable when an item is edited; a deleted question deletes its scores.</summary>
public class ToeicQuestionScore
{
  public int UserId { get; private set; }
  public ToeicQuestionId QuestionId { get; private set; }
  public int Score { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  private ToeicQuestionScore() { }

  public ToeicQuestionScore(int userId, ToeicQuestionId questionId)
  {
    UserId = userId;
    QuestionId = questionId;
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

/// <summary>A personal tag one user put on a dictionary word in the learning PWA, from a listening script:
/// "hard" (can't hear it) or "unknown" (doesn't know it). The PWA shows them as tags, so the usual word practice
/// can pick them. A deleted word deletes its marks.</summary>
public class WordMark
{
  public static readonly string[] Tags = ["hard", "unknown"];

  public int Id { get; private set; }
  public int UserId { get; private set; }
  public DictionaryWordId WordId { get; private set; }
  public string Tag { get; private set; } = "";

  private WordMark() { }

  public WordMark(int userId, DictionaryWordId wordId, string tag)
  {
    UserId = userId;
    WordId = wordId;
    Tag = tag;
  }
}
