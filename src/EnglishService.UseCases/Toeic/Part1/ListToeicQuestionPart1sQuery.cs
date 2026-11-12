namespace EnglishService.UseCases.Toeic.Part1;

public record ListToeicQuestionPart1sQuery(string? Search, int[]? TagIds, int Page = 1, int Take = 20)
    : IQuery<Result<PagedList<ToeicQuestionPart1SummaryDto>>>;

public class ListToeicQuestionPart1sHandler(IListToeicQuestionPart1QueryService _queryService)
    : IQueryHandler<ListToeicQuestionPart1sQuery, Result<PagedList<ToeicQuestionPart1SummaryDto>>>
{
    public async ValueTask<Result<PagedList<ToeicQuestionPart1SummaryDto>>> Handle(
        ListToeicQuestionPart1sQuery query, CancellationToken ct)
    {
        var result = await _queryService.ListAsync(query.Search, query.TagIds, query.Page, query.Take, ct);
        return Result.Success(result);
    }
}
