using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part2;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part2;

public record GetToeicQuestionPart2Request
{
    [FromRoute] public int Id { get; set; }
}

public class GetToeicQuestionPart2Endpoint(IMediator mediator)
    : Endpoint<GetToeicQuestionPart2Request, Results<Ok<ToeicQuestionPart2DetailDto>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part2s/{id}");
        Tags("Toeic.Part2");
    }

    public override async Task<Results<Ok<ToeicQuestionPart2DetailDto>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetToeicQuestionPart2Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetToeicQuestionPart2Query(req.Id), ct);
        return result.ToGetByIdResult(dto => dto);
    }
}
