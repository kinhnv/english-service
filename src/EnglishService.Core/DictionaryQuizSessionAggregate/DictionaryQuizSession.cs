using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Core.DictionaryQuizSessionAggregate;

public class DictionaryQuizSession : EntityBase<DictionaryQuizSession, DictionaryQuizSessionId>, IAggregateRoot
{
    public UserId UserId { get; private set; }
    public DateTime StartedAt { get; private set; }
    public int TotalQuestions { get; private set; }
    public int CorrectCount { get; private set; }

    public IReadOnlyCollection<DictionaryQuizSessionAnswer> Answers { get; private set; } = [];

    public DictionaryQuizSession(DateTime startedAt, int totalQuestions, int correctCount, UserId userId)
    {
        UserId = userId;
        StartedAt = startedAt;
        TotalQuestions = totalQuestions;
        CorrectCount = correctCount;
        Answers = new List<DictionaryQuizSessionAnswer>();
    }

    public void AddAnswer(DictionaryWordId wordId, bool isCorrect, DictionaryQuizMode mode)
    {
        var list = (List<DictionaryQuizSessionAnswer>)Answers;
        list.Add(new DictionaryQuizSessionAnswer(Id, wordId, isCorrect, mode));
    }
}
