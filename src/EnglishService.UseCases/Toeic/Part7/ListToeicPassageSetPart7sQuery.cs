using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part7;

public record ListToeicPassageSetPart7sQuery(string? Search, int[]? TagIds, int Page, int PageSize)
    : IQuery<Result<PagedList<ToeicPassageSetPart7SummaryDto>>>;

public class ListToeicPassageSetPart7sHandler(IListToeicPassageSetPart7sQueryService _queryService)
    : IQueryHandler<ListToeicPassageSetPart7sQuery, Result<PagedList<ToeicPassageSetPart7SummaryDto>>>
{
    public async ValueTask<Result<PagedList<ToeicPassageSetPart7SummaryDto>>> Handle(
        ListToeicPassageSetPart7sQuery query, CancellationToken ct)
    {
        var result = await _queryService.ListAsync(query.Search, query.TagIds, query.Page, query.PageSize, ct);
        return Result.Success(result);
    }
}
