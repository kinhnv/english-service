using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part3;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part3;

public record GetToeicConversationPart3Request
{
    [FromRoute] public int Id { get; set; }
}

public class GetToeicConversationPart3Endpoint(IMediator mediator)
    : Endpoint<GetToeicConversationPart3Request, Results<Ok<ToeicConversationPart3DetailDto>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-conversation-part3s/{id}");
        Tags("Toeic.Part3");
    }

    public override async Task<Results<Ok<ToeicConversationPart3DetailDto>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetToeicConversationPart3Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetToeicConversationPart3Query(req.Id), ct);
        return result.ToGetByIdResult(dto => dto);
    }
}
