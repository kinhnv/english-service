using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part5;

public record ListToeicQuestionPart5sQuery(string? Search, int[]? TagIds, int Page, int Take)
    : IQuery<Result<PagedList<ToeicQuestionPart5SummaryDto>>>;

public class ListToeicQuestionPart5sHandler(IListToeicQuestionPart5sQueryService _queryService)
    : IQueryHandler<ListToeicQuestionPart5sQuery, Result<PagedList<ToeicQuestionPart5SummaryDto>>>
{
    public async ValueTask<Result<PagedList<ToeicQuestionPart5SummaryDto>>> Handle(ListToeicQuestionPart5sQuery query, CancellationToken ct)
    {
        var result = await _queryService.ListAsync(query.Search, query.TagIds, query.Page, query.Take, ct);
        return Result.Success(result);
    }
}
