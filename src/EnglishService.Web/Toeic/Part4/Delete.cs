using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part4;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part4;

public record DeleteToeicTalkPart4Request
{
    [FromRoute] public int Id { get; set; }
}

public class DeleteToeicTalkPart4Endpoint(IMediator mediator)
    : Endpoint<DeleteToeicTalkPart4Request, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/api/toeic/toeic-talk-part4s/{Id}");
        Tags("Toeic.Part4");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteToeicTalkPart4Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteToeicTalkPart4Command(req.Id), ct);
        return result.ToDeleteResult();
    }
}
