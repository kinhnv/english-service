using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part1;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part1;

public record GetToeicQuestionPart1Request
{
    [FromRoute] public int Id { get; set; }
}

public class GetToeicQuestionPart1Endpoint(IMediator mediator)
    : Endpoint<GetToeicQuestionPart1Request, Results<Ok<ToeicQuestionPart1DetailDto>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part1s/{id}");
        Tags("Toeic.Part1");
    }

    public override async Task<Results<Ok<ToeicQuestionPart1DetailDto>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetToeicQuestionPart1Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetToeicQuestionPart1Query(req.Id), ct);
        return result.ToGetByIdResult(dto => dto);
    }
}
