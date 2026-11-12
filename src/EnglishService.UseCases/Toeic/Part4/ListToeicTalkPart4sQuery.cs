using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part4;

public record ListToeicTalkPart4sQuery(string? Search, int[]? TagIds, int Page, int PageSize)
    : IQuery<Result<PagedList<ToeicTalkPart4SummaryDto>>>;

public class ListToeicTalkPart4sHandler(IListToeicTalkPart4sQueryService _queryService)
    : IQueryHandler<ListToeicTalkPart4sQuery, Result<PagedList<ToeicTalkPart4SummaryDto>>>
{
    public async ValueTask<Result<PagedList<ToeicTalkPart4SummaryDto>>> Handle(
        ListToeicTalkPart4sQuery query, CancellationToken ct)
    {
        var result = await _queryService.ListAsync(query.Search, query.TagIds, query.Page, query.PageSize, ct);
        return Result.Success(result);
    }
}
