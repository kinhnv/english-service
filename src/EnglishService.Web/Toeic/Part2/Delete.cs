using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part2;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part2;

public record DeleteToeicQuestionPart2Request
{
    [FromRoute] public int Id { get; set; }
}

public class DeleteToeicQuestionPart2Endpoint(IMediator mediator)
    : Endpoint<DeleteToeicQuestionPart2Request, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/api/toeic/toeic-question-part2s/{id}");
        Tags("Toeic.Part2");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteToeicQuestionPart2Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteToeicQuestionPart2Command(req.Id), ct);
        return result.ToDeleteResult();
    }
}
