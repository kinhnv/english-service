using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnglishService.UseCases.Toeic.Part1;

namespace EnglishService.Web.Toeic.Part1;

public record DeleteToeicQuestionPart1Request
{
    [FromRoute] public int Id { get; set; }
}

public class DeleteToeicQuestionPart1Endpoint(IMediator mediator)
    : Endpoint<DeleteToeicQuestionPart1Request, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/api/toeic/toeic-question-part1s/{id}");
        Tags("Toeic.Part1");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteToeicQuestionPart1Request req, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new DeleteToeicQuestionPart1Command(req.Id), ct);

            return result.Status switch
            {
                ResultStatus.Ok => TypedResults.NoContent(),
                ResultStatus.NotFound => TypedResults.NotFound(),
                _ => TypedResults.Problem(detail: string.Join("; ", result.Errors), statusCode: result.Status == ResultStatus.Conflict ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest)
            };
        }
        catch (DbUpdateException)
        {
            return TypedResults.Problem(detail: "Question is referenced by other records", statusCode: StatusCodes.Status409Conflict);
        }
    }
}
