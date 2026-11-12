using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Tags;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Tags;

public record CreateTagRequest
{
    public const string Route = "/api/english/tags";
    public string Name { get; set; } = string.Empty;
}

public record CreateTagResponse(int Id);

public class CreateTagValidator : Validator<CreateTagRequest>
{
    public CreateTagValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
    }
}

public class CreateTagEndpoint(IMediator mediator)
    : Endpoint<CreateTagRequest, Results<Created<CreateTagResponse>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post(CreateTagRequest.Route);
        Tags("English");
    }

    public override async Task<Results<Created<CreateTagResponse>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateTagRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateTagCommand(req.Name), ct);
        return result.ToCreatedResult(
            id => $"/api/english/tags/{id.Value}",
            id => new CreateTagResponse(id.Value));
    }
}
