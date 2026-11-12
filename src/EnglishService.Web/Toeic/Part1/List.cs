using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part1;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part1;

public class ListToeicQuestionPart1sRequest : PagedRequest
{
    public string? Search { get; set; }
    public string? Tags { get; set; }
}

public class ListToeicQuestionPart1sEndpoint(IMediator mediator)
    : Endpoint<ListToeicQuestionPart1sRequest, Ok<PagedList<ToeicQuestionPart1SummaryDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part1s");
        Tags("Toeic.Part1");
    }

    public override async Task<Ok<PagedList<ToeicQuestionPart1SummaryDto>>> ExecuteAsync(
        ListToeicQuestionPart1sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new ListToeicQuestionPart1sQuery(req.Search, tagIds, req.Page, req.Take), ct);
        return result.ToOkOnlyResult(data => data);
    }
}
