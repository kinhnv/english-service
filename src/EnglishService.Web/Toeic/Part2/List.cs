using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part2;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part2;

public class ListToeicQuestionPart2sRequest : PagedRequest
{
    public string? Search { get; set; }
    public string? Tags { get; set; }
}

public class ListToeicQuestionPart2sEndpoint(IMediator mediator)
    : Endpoint<ListToeicQuestionPart2sRequest, Ok<PagedList<ToeicQuestionPart2SummaryDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part2s");
        Tags("Toeic.Part2");
    }

    public override async Task<Ok<PagedList<ToeicQuestionPart2SummaryDto>>> ExecuteAsync(
        ListToeicQuestionPart2sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new ListToeicQuestionPart2sQuery(req.Search, tagIds, req.Page, req.Take), ct);
        return result.ToOkOnlyResult(data => data);
    }
}
