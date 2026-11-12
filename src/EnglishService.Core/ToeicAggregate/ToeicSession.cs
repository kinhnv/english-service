using EnglishService.Core.UserAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicSession : EntityBase<ToeicSession, ToeicSessionId>, IAggregateRoot
{
  public DateTime StartedAt { get; private set; }
  public int TotalQuestions { get; private set; }
  public int CorrectCount { get; private set; }

  public UserId UserId { get; private set; }

  public ToeicPart Part { get; private set; }

  public ICollection<ToeicSessionAnswer> Answers { get; private set; } = [];
  public ICollection<ToeicSessionTag> ToeicSessionTags { get; private set; } = [];
  public ICollection<Part1ToeicSessionAnswer> Part1Answers { get; private set; } = [];
  public ICollection<Part2QuizSessionAnswer> Part2Answers { get; private set; } = [];
  public ICollection<Part6QuizSessionAnswer> Part6Answers { get; private set; } = [];
  public ICollection<Part3QuizSessionAnswer> Part3Answers { get; private set; } = [];
  public ICollection<Part4QuizSessionAnswer> Part4Answers { get; private set; } = [];
  public ICollection<Part7QuizSessionAnswer> Part7Answers { get; private set; } = [];

  public ToeicSession(UserId userId, int totalQuestions, int correctCount, ToeicPart part)
  {
    UserId = userId;
    TotalQuestions = totalQuestions;
    CorrectCount = correctCount;
    Part = part;
    StartedAt = DateTime.UtcNow.AddHours(7);
  }
}
