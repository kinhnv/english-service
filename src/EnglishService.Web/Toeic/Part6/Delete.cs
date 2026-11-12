using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part6;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part6;

public record DeleteToeicPassagePart6Request
{
    [FromRoute] public int Id { get; set; }
}

public class DeleteToeicPassagePart6Endpoint(IMediator mediator)
    : Endpoint<DeleteToeicPassagePart6Request, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/api/toeic/toeic-passage-part6s/{id}");
        Tags("Toeic.Part6");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteToeicPassagePart6Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteToeicPassagePart6Command(req.Id), ct);
        return result.ToDeleteResult();
    }
}
