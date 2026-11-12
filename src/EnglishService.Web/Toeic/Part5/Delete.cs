using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part5;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part5;

public record DeleteToeicQuestionPart5Request
{
    [FromRoute] public int Id { get; set; }
}

public class DeleteToeicQuestionPart5Endpoint(IMediator mediator)
    : Endpoint<DeleteToeicQuestionPart5Request, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/api/toeic/toeic-question-part5s/{id}");
        Tags("Toeic.Part5");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteToeicQuestionPart5Request req, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteToeicQuestionPart5Command(req.Id), ct);
        return result.ToDeleteResult();
    }
}
