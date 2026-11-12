using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part6;

public record ListToeicPassagePart6sQuery(string? Search, int[]? TagIds, int Page, int PageSize)
    : IQuery<Result<PagedList<ToeicPassagePart6SummaryDto>>>;

public class ListToeicPassagePart6sHandler(IListToeicPassagePart6sQueryService _queryService)
    : IQueryHandler<ListToeicPassagePart6sQuery, Result<PagedList<ToeicPassagePart6SummaryDto>>>
{
    public async ValueTask<Result<PagedList<ToeicPassagePart6SummaryDto>>> Handle(
        ListToeicPassagePart6sQuery query, CancellationToken ct)
    {
        var result = await _queryService.ListAsync(query.Search, query.TagIds, query.Page, query.PageSize, ct);
        return Result.Success(result);
    }
}
