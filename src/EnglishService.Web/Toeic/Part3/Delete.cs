using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part3;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part3;

public record DeleteToeicConversationPart3Request
{
    [FromRoute] public int Id { get; set; }
}

public class DeleteToeicConversationPart3Endpoint(IMediator mediator)
    : Endpoint<DeleteToeicConversationPart3Request, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/api/toeic/toeic-conversation-part3s/{Id}");
        Tags("Toeic.Part3");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteToeicConversationPart3Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteToeicConversationPart3Command(req.Id), ct);
        return result.ToDeleteResult();
    }
}
