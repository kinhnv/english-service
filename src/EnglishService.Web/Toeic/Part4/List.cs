using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part4;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part4;

public class ListToeicTalkPart4sRequest : PagedRequest
{
    public string? Search { get; set; }
    public string? Tags { get; set; }
}

public class ListToeicTalkPart4sEndpoint(IMediator mediator)
    : Endpoint<ListToeicTalkPart4sRequest, Ok<PagedList<ToeicTalkPart4SummaryDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-talk-part4s");
        Tags("Toeic.Part4");
    }

    public override async Task<Ok<PagedList<ToeicTalkPart4SummaryDto>>> ExecuteAsync(
        ListToeicTalkPart4sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new ListToeicTalkPart4sQuery(req.Search, tagIds, req.Page, req.Take), ct);
        return result.ToOkOnlyResult(data => data);
    }
}
