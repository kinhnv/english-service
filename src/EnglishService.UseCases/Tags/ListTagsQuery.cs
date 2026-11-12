using EnglishService.UseCases;

namespace EnglishService.UseCases.Tags;

public record ListTagsQuery() : IQuery<Result<IEnumerable<TagSummaryDto>>>;

public class ListTagsHandler(IListTagsQueryService _queryService)
  : IQueryHandler<ListTagsQuery, Result<IEnumerable<TagSummaryDto>>>
{
    public async ValueTask<Result<IEnumerable<TagSummaryDto>>> Handle(ListTagsQuery query, CancellationToken ct)
    {
        var result = await _queryService.ListAsync(ct);
        return Result.Success(result);
    }
}
