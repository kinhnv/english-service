using Ardalis.Result;
using Mediator;

namespace EnglishService.UseCases.Dictionary.ListDictionaryQuizSessions;

public record ListDictionaryQuizSessionsQuery(int Page, int PageSize)
    : IQuery<Result<(IReadOnlyList<DictionaryQuizSessionDto> Items, int TotalCount)>>;

public class ListDictionaryQuizSessionsHandler(IListDictionaryQuizSessionsQueryService _queryService, ICurrentUserService _currentUserService)
    : IQueryHandler<ListDictionaryQuizSessionsQuery, Result<(IReadOnlyList<DictionaryQuizSessionDto> Items, int TotalCount)>>
{
    public async ValueTask<Result<(IReadOnlyList<DictionaryQuizSessionDto> Items, int TotalCount)>> Handle(
        ListDictionaryQuizSessionsQuery query, CancellationToken ct)
    {
        var userId = await _currentUserService.GetCurrentUserIdAsync(ct);
        var result = await _queryService.ListAsync(userId, query.Page, query.PageSize, ct);
        return Result.Success(result);
    }
}
