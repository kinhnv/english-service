using FastEndpoints;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.Web.Toeic.Part5;

public record UpdateToeicQuestionPart5Request
{
    [FromRoute] public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<AnswerInputRequest> Answers { get; set; } = [];
}

public class UpdateToeicQuestionPart5Validator : Validator<UpdateToeicQuestionPart5Request>
{
    public UpdateToeicQuestionPart5Validator()
    {
        RuleFor(x => x.Text).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Answers).Must(a => a.Count() == 4 && a.Count(x => x.IsCorrect) == 1);
    }
}

public class UpdateToeicQuestionPart5Endpoint(IMediator mediator)
    : Endpoint<UpdateToeicQuestionPart5Request, Results<NoContent, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put("/api/toeic/toeic-question-part5s/{id}");
        Tags("Toeic.Part5");
    }

    public override async Task<Results<NoContent, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateToeicQuestionPart5Request req, CancellationToken ct)
    {
        var command = new UpdateToeicQuestionPart5Command(
            req.Id,
            req.Text,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Answers.Select(a => new AnswerInput(a.Text, a.IsCorrect)));

        var result = await mediator.Send(command, ct);
        return result.Status switch
        {
            ResultStatus.Ok => TypedResults.NoContent(),
            ResultStatus.NotFound => TypedResults.NotFound(),
            ResultStatus.Invalid => TypedResults.ValidationProblem(
                result.ValidationErrors
                    .GroupBy(e => e.Identifier ?? string.Empty)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),
            _ => TypedResults.Problem(
                title: "Update failed",
                detail: string.Join("; ", result.Errors),
                statusCode: result.Status == ResultStatus.Conflict ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest)
        };
    }
}
