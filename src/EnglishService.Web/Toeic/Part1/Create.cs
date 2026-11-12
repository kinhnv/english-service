using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part1;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part1;

public record AnswerInputRequest(string Text, bool IsCorrect);

public record CreateToeicQuestionPart1Request
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? AudioUrl { get; set; }
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<AnswerInputRequest> Answers { get; set; } = [];
}

public record CreateToeicQuestionPart1Response(int Id);

public class CreateToeicQuestionPart1Validator : Validator<CreateToeicQuestionPart1Request>
{
    public CreateToeicQuestionPart1Validator()
    {
        RuleFor(x => x.ImageUrl).NotEmpty();
        RuleFor(x => x.AudioUrl).MaximumLength(500).When(x => x.AudioUrl != null);
        RuleFor(x => x.Answers)
            .Must(a => a.Count() == 4 && a.Count(x => x.IsCorrect) == 1)
            .Must(a => a.All(x => !string.IsNullOrWhiteSpace(x.Text)));
    }
}

public class CreateToeicQuestionPart1Endpoint(IMediator mediator)
    : Endpoint<CreateToeicQuestionPart1Request, Results<Created<CreateToeicQuestionPart1Response>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-question-part1s");
        Tags("Toeic.Part1");
    }

    public override async Task<Results<Created<CreateToeicQuestionPart1Response>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateToeicQuestionPart1Request req, CancellationToken ct)
    {
        var command = new CreateToeicQuestionPart1Command(
            req.ImageUrl,
            req.AudioUrl,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Answers.Select(a => new CreateToeicPart1AnswerInput(a.Text, a.IsCorrect)).ToList());

        var result = await mediator.Send(command, ct);
        return result.ToCreatedResult(
            id => $"/api/toeic/toeic-question-part1s/{id.Value}",
            id => new CreateToeicQuestionPart1Response(id.Value));
    }
}
