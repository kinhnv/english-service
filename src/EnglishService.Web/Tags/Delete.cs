using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using EnglishService.UseCases.Tags;

namespace EnglishService.Web.Tags;

public record DeleteTagRequest
{
    public const string Route = "/api/english/tags/{id}";
    public int Id { get; set; }
    public bool Force { get; set; }
}

public class DeleteTagEndpoint(IMediator mediator)
    : Endpoint<DeleteTagRequest, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete(DeleteTagRequest.Route);
        Tags("English");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteTagRequest req, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new DeleteTagCommand(req.Id, req.Force), ct);

            return result.Status switch
            {
                ResultStatus.Ok => TypedResults.NoContent(),
                ResultStatus.NotFound => TypedResults.NotFound(),
                ResultStatus.Conflict => TypedResults.Problem(detail: string.Join("; ", result.Errors), statusCode: StatusCodes.Status409Conflict),
                _ => TypedResults.Problem(detail: string.Join("; ", result.Errors), statusCode: StatusCodes.Status400BadRequest)
            };
        }
        catch (DbUpdateException)
        {
            return TypedResults.Problem(detail: "Tag is referenced by other records", statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
