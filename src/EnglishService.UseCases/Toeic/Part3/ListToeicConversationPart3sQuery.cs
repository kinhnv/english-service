using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part3;

public record ListToeicConversationPart3sQuery(string? Search, int[]? TagIds, int Page, int PageSize)
    : IQuery<Result<PagedList<ToeicConversationPart3SummaryDto>>>;

public class ListToeicConversationPart3sHandler(IListToeicConversationPart3sQueryService _queryService)
    : IQueryHandler<ListToeicConversationPart3sQuery, Result<PagedList<ToeicConversationPart3SummaryDto>>>
{
    public async ValueTask<Result<PagedList<ToeicConversationPart3SummaryDto>>> Handle(
        ListToeicConversationPart3sQuery query, CancellationToken ct)
    {
        var result = await _queryService.ListAsync(query.Search, query.TagIds, query.Page, query.PageSize, ct);
        return Result.Success(result);
    }
}
