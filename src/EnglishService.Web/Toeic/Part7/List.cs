using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part7;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part7;

public class ListToeicPassageSetPart7sRequest
{
    public string? Search { get; set; }
    public string? Tags { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class ListToeicPassageSetPart7sEndpoint(IMediator mediator)
    : Endpoint<ListToeicPassageSetPart7sRequest, Ok<PagedResponse<ToeicPassageSetPart7SummaryDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-passage-set-part7s");
        Tags("Toeic.Part7");
    }

    public override async Task<Ok<PagedResponse<ToeicPassageSetPart7SummaryDto>>> ExecuteAsync(
        ListToeicPassageSetPart7sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new ListToeicPassageSetPart7sQuery(req.Search, tagIds, req.Page, req.PageSize), ct);
        return result.ToOkOnlyResult(pagedList => new PagedResponse<ToeicPassageSetPart7SummaryDto>(pagedList.Items, pagedList.TotalCount));
    }
}
