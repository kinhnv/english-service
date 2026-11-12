using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Sessions;

namespace EnglishService.Web.Toeic.Sessions;

public class ListToeicSessionsRequest : PagedRequest
{
    public string? Part { get; set; }
}

public class ListToeicSessionsEndpoint(IMediator mediator)
    : Endpoint<ListToeicSessionsRequest, Ok<PagedResponse<ToeicSessionSummaryDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/sessions");
        Tags("Toeic");
    }

    public override async Task<Ok<PagedResponse<ToeicSessionSummaryDto>>> ExecuteAsync(ListToeicSessionsRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new ListToeicSessionsQuery(req.Page, req.Take, req.Part), ct);
        return TypedResults.Ok(new PagedResponse<ToeicSessionSummaryDto>(result.Value.Items.ToList(), result.Value.TotalCount));
    }
}
