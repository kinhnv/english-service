using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part5;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part5;

public record GetToeicQuestionPart5Request
{
    [FromRoute] public int Id { get; set; }
}

public class GetToeicQuestionPart5Endpoint(IMediator mediator)
    : Endpoint<GetToeicQuestionPart5Request, Results<Ok<ToeicQuestionPart5DetailDto>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part5s/{id}");
        Tags("Toeic.Part5");
    }

    public override async Task<Results<Ok<ToeicQuestionPart5DetailDto>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetToeicQuestionPart5Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetToeicQuestionPart5Query(req.Id), ct);
        return result.ToGetByIdResult(dto => dto);
    }
}
