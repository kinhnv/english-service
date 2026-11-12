using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Sessions;

public record ListToeicSessionsQuery(int Page, int Take, string? Part = null)
    : IQuery<Result<PagedList<ToeicSessionSummaryDto>>>;

public class ListToeicSessionsHandler(IListToeicSessionsQueryService _queryService, ICurrentUserService _currentUserService)
    : IQueryHandler<ListToeicSessionsQuery, Result<PagedList<ToeicSessionSummaryDto>>>
{
    public async ValueTask<Result<PagedList<ToeicSessionSummaryDto>>> Handle(ListToeicSessionsQuery query, CancellationToken ct)
    {
        var userId = await _currentUserService.GetCurrentUserIdAsync(ct);

        ToeicPart? part = null;
        if (query.Part != null && !ToeicPart.TryFromName(query.Part, true, out part))
            return Result.Error("Invalid part name");

        var result = await _queryService.ListAsync(userId, query.Page, query.Take, part, ct);
        return Result.Success(result);
    }
}
