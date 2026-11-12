using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.Web.Toeic.Part5;

public class ListToeicQuestionPart5sRequest : PagedRequest
{
    public string? Search { get; set; }
    public string? Tags { get; set; }
}

public class ListToeicQuestionPart5sEndpoint(IMediator mediator)
    : Endpoint<ListToeicQuestionPart5sRequest, Ok<PagedResponse<ToeicQuestionPart5SummaryDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part5s");
        Tags("Toeic.Part5");
    }

    public override async Task<Ok<PagedResponse<ToeicQuestionPart5SummaryDto>>> ExecuteAsync(ListToeicQuestionPart5sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new ListToeicQuestionPart5sQuery(req.Search, tagIds, req.Page, req.Take), ct);
        return TypedResults.Ok(new PagedResponse<ToeicQuestionPart5SummaryDto>(result.Value.Items.ToList(), result.Value.TotalCount));
    }
}
