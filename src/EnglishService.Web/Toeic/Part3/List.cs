using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part3;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part3;

public class ListToeicConversationPart3sRequest : PagedRequest
{
    public string? Search { get; set; }
    public string? Tags { get; set; }
}

public class ListToeicConversationPart3sEndpoint(IMediator mediator)
    : Endpoint<ListToeicConversationPart3sRequest, Ok<PagedList<ToeicConversationPart3SummaryDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-conversation-part3s");
        Tags("Toeic.Part3");
    }

    public override async Task<Ok<PagedList<ToeicConversationPart3SummaryDto>>> ExecuteAsync(
        ListToeicConversationPart3sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new ListToeicConversationPart3sQuery(req.Search, tagIds, req.Page, req.Take), ct);
        return result.ToOkOnlyResult(data => data);
    }
}
