using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part5;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part5;

public record AnswerInputRequest(string Text, bool IsCorrect);

public record CreateToeicQuestionPart5Request
{
    public string Text { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<AnswerInputRequest> Answers { get; set; } = [];
}

public record CreateToeicQuestionPart5Response(int Id);

public class CreateToeicQuestionPart5Validator : Validator<CreateToeicQuestionPart5Request>
{
    public CreateToeicQuestionPart5Validator()
    {
        RuleFor(x => x.Text).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Answers).Must(a => a.Count() == 4 && a.Count(x => x.IsCorrect) == 1);
    }
}

public class CreateToeicQuestionPart5Endpoint(IMediator mediator)
    : Endpoint<CreateToeicQuestionPart5Request, Results<Created<CreateToeicQuestionPart5Response>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-question-part5s");
        Tags("Toeic.Part5");
    }

    public override async Task<Results<Created<CreateToeicQuestionPart5Response>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateToeicQuestionPart5Request req, CancellationToken ct)
    {
        var command = new CreateToeicQuestionPart5Command(
            req.Text,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Answers.Select(a => new AnswerInput(a.Text, a.IsCorrect)));

        var result = await mediator.Send(command, ct);
        return result.ToCreatedResult(
            id => $"/api/toeic/toeic-question-part5s/{id.Value}",
            id => new CreateToeicQuestionPart5Response(id.Value));
    }
}
