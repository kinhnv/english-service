using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part7;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part7;

public record DeleteToeicPassageSetPart7Request
{
    [FromRoute] public int Id { get; set; }
}

public class DeleteToeicPassageSetPart7Endpoint(IMediator mediator)
    : Endpoint<DeleteToeicPassageSetPart7Request, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/api/toeic/toeic-passage-set-part7s/{id}");
        Tags("Toeic.Part7");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteToeicPassageSetPart7Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteToeicPassageSetPart7Command(req.Id), ct);
        return result.ToDeleteResult();
    }
}
