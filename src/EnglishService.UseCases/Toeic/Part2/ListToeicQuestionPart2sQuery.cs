namespace EnglishService.UseCases.Toeic.Part2;

public record ListToeicQuestionPart2sQuery(string? Search, IEnumerable<int>? TagIds, int Page = 1, int Take = 20)
    : IQuery<Result<PagedList<ToeicQuestionPart2SummaryDto>>>;

public class ListToeicQuestionPart2sHandler(IListToeicQuestionPart2QueryService _queryService)
    : IQueryHandler<ListToeicQuestionPart2sQuery, Result<PagedList<ToeicQuestionPart2SummaryDto>>>
{
    public async ValueTask<Result<PagedList<ToeicQuestionPart2SummaryDto>>> Handle(
        ListToeicQuestionPart2sQuery query, CancellationToken ct)
    {
        var result = await _queryService.ListAsync(query.Search, query.TagIds ?? [], query.Page, query.Take, ct);
        return Result.Success(result);
    }
}
