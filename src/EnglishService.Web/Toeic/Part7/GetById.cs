using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part7;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part7;

public record GetToeicPassageSetPart7Request
{
    [FromRoute] public int Id { get; set; }
}

public class GetToeicPassageSetPart7Endpoint(IMediator mediator)
    : Endpoint<GetToeicPassageSetPart7Request, Results<Ok<ToeicPassageSetPart7DetailDto>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-passage-set-part7s/{id}");
        Tags("Toeic.Part7");
    }

    public override async Task<Results<Ok<ToeicPassageSetPart7DetailDto>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetToeicPassageSetPart7Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetToeicPassageSetPart7Query(req.Id), ct);
        return result.ToGetByIdResult(dto => dto);
    }
}
