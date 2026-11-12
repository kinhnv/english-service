using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Sessions;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Sessions;

public record GetToeicSessionRequest
{
    [FromRoute] public int Id { get; set; }
}

public class GetToeicSessionEndpoint(IMediator mediator)
    : Endpoint<GetToeicSessionRequest, Results<Ok<ToeicSessionDetailDto>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/sessions/{id}");
        Tags("Toeic");
    }

    public override async Task<Results<Ok<ToeicSessionDetailDto>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetToeicSessionRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetToeicSessionQuery(req.Id), ct);
        return result.ToGetByIdResult(dto => dto);
    }
}
