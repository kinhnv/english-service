using FastEndpoints;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Tags;

namespace EnglishService.Web.Tags;

public record UpdateTagRequest
{
    public const string Route = "/api/english/tags/{id}";
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class UpdateTagValidator : Validator<UpdateTagRequest>
{
    public UpdateTagValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
    }
}

public class UpdateTagEndpoint(IMediator mediator)
    : Endpoint<UpdateTagRequest, Results<NoContent, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put(UpdateTagRequest.Route);
        Tags("English");
    }

    public override async Task<Results<NoContent, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateTagRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateTagCommand(req.Id, req.Name), ct);
        return result.Status switch
        {
            Ardalis.Result.ResultStatus.Ok => TypedResults.NoContent(),
            Ardalis.Result.ResultStatus.NotFound => TypedResults.NotFound(),
            _ => TypedResults.Problem(
                title: "Update failed",
                detail: string.Join("; ", result.Errors),
                statusCode: StatusCodes.Status400BadRequest)
        };
    }
}
