using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases;
using EnglishService.UseCases.Tags;

namespace EnglishService.Web.Tags;

public record ListTagsResponse(IEnumerable<TagSummaryDto> Tags);

public class List(IMediator mediator)
    : EndpointWithoutRequest<Ok<ListTagsResponse>>
{
    public override void Configure()
    {
        Get("/api/english/tags");
        Tags("English");
    }

    public override async Task<Ok<ListTagsResponse>> ExecuteAsync(CancellationToken ct)
    {
        var result = await mediator.Send(new ListTagsQuery(), ct);
        return TypedResults.Ok(new ListTagsResponse(result.Value));
    }
}
