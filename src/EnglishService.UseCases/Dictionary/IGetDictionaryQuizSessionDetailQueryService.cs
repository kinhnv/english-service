using EnglishService.Core.UserAggregate;

namespace EnglishService.UseCases.Dictionary;

public interface IGetDictionaryQuizSessionDetailQueryService
{
    Task<DictionaryQuizSessionDetailDto?> GetAsync(int sessionId, UserId userId, CancellationToken ct);
}

public record DictionaryQuizSessionDetailDto(
    int Id,
    DateTime StartedAt,
    int TotalQuestions,
    int CorrectCount,
    IReadOnlyList<DictionaryQuizSessionAnswerDto> Answers);

public record DictionaryQuizSessionAnswerDto(
    int WordId,
    string Word,
    string WordType,
    string VietnameseMeaning,
    int Score,
    bool IsCorrect,
    string Mode);
