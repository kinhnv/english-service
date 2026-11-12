using EnglishService.Core.UserAggregate;

namespace EnglishService.UseCases.Dictionary;

public interface IListDictionaryQuizSessionsQueryService
{
    Task<(IReadOnlyList<DictionaryQuizSessionDto> Items, int TotalCount)> ListAsync(UserId userId, int page, int pageSize, CancellationToken ct);
}

public record DictionaryQuizSessionDto(int Id, DateTime StartedAt, int TotalQuestions, int CorrectCount);
