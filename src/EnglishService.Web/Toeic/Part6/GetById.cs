using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part6;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part6;

public record GetToeicPassagePart6Request
{
    [FromRoute] public int Id { get; set; }
}

public class GetToeicPassagePart6Endpoint(IMediator mediator)
    : Endpoint<GetToeicPassagePart6Request, Results<Ok<ToeicPassagePart6DetailDto>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-passage-part6s/{Id}");
        Tags("Toeic.Part6");
    }

    public override async Task<Results<Ok<ToeicPassagePart6DetailDto>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetToeicPassagePart6Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetToeicPassagePart6Query(req.Id), ct);
        return result.ToGetByIdResult(dto => dto);
    }
}
