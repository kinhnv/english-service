using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Sessions;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Sessions;

public record SessionAnswerInputRequest(int QuestionId, int? SelectedAnswerId);

public record CreateToeicSessionRequest
{
    public int[] TagIds { get; set; } = [];
    public IEnumerable<SessionAnswerInputRequest> Answers { get; set; } = [];
    public string Part { get; set; } = string.Empty;
}

public record CreateToeicSessionResponse(int Id);

public class CreateToeicSessionValidator : Validator<CreateToeicSessionRequest>
{
    public CreateToeicSessionValidator()
    {
        RuleFor(x => x.Answers).NotEmpty();
        RuleFor(x => x.Part).Must(p => p == "part1" || p == "part2" || p == "part5" || p == "part6")
            .WithMessage("Part phải là 'part1', 'part2', 'part5' hoặc 'part6'");
    }
}

public class CreateToeicSessionEndpoint(IMediator mediator)
    : Endpoint<CreateToeicSessionRequest, Results<Created<CreateToeicSessionResponse>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/api/toeic/sessions");
        Tags("Toeic");
    }

    public override async Task<Results<Created<CreateToeicSessionResponse>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateToeicSessionRequest req, CancellationToken ct)
    {
        var command = new CreateToeicSessionCommand(
            req.TagIds,
            req.Answers.Select(a => new SessionAnswerInput(a.QuestionId, a.SelectedAnswerId)),
            req.Part);

        var result = await mediator.Send(command, ct);
        return result.ToCreatedResult(
            id => $"/api/toeic/sessions/{id.Value}",
            id => new CreateToeicSessionResponse(id.Value));
    }
}
