using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part4;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part4;

public record GetToeicTalkPart4Request
{
    [FromRoute] public int Id { get; set; }
}

public class GetToeicTalkPart4Endpoint(IMediator mediator)
    : Endpoint<GetToeicTalkPart4Request, Results<Ok<ToeicTalkPart4DetailDto>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-talk-part4s/{Id}");
        Tags("Toeic.Part4");
    }

    public override async Task<Results<Ok<ToeicTalkPart4DetailDto>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetToeicTalkPart4Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetToeicTalkPart4Query(req.Id), ct);
        return result.ToGetByIdResult(dto => dto);
    }
}
