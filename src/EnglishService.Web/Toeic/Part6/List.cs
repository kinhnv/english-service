using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part6;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part6;

public class ListToeicPassagePart6sRequest : PagedRequest
{
    public string? Search { get; set; }
    public string? Tags { get; set; }
}

public class ListToeicPassagePart6sEndpoint(IMediator mediator)
    : Endpoint<ListToeicPassagePart6sRequest, Ok<PagedList<ToeicPassagePart6SummaryDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-passage-part6s");
        Tags("Toeic.Part6");
    }

    public override async Task<Ok<PagedList<ToeicPassagePart6SummaryDto>>> ExecuteAsync(
        ListToeicPassagePart6sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new ListToeicPassagePart6sQuery(req.Search, tagIds, req.Page, req.Take), ct);
        return result.ToOkOnlyResult(data => data);
    }
}
