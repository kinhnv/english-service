using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.Core.DictionaryQuizSessionAggregate;

public class DictionaryQuizSessionAnswer
{
    public int Id { get; private set; }
    public DictionaryQuizSessionId DictionaryQuizSessionId { get; private set; }
    public DictionaryWordId DictionaryWordId { get; private set; }
    public bool IsCorrect { get; private set; }
    public DictionaryQuizMode Mode { get; private set; }

    public DictionaryQuizSessionAnswer(
        DictionaryQuizSessionId dictionaryQuizSessionId,
        DictionaryWordId dictionaryWordId,
        bool isCorrect,
        DictionaryQuizMode mode)
    {
        DictionaryQuizSessionId = dictionaryQuizSessionId;
        DictionaryWordId = dictionaryWordId;
        IsCorrect = isCorrect;
        Mode = mode;
    }
}
