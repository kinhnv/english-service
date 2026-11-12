using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part1;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part1;

public record UpdateToeicQuestionPart1Request
{
    [FromRoute] public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AudioUrl { get; set; }
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<AnswerInputRequest> Answers { get; set; } = [];
}

public class UpdateToeicQuestionPart1Validator : Validator<UpdateToeicQuestionPart1Request>
{
    public UpdateToeicQuestionPart1Validator()
    {
        RuleFor(x => x.ImageUrl).NotEmpty();
        RuleFor(x => x.AudioUrl).MaximumLength(500).When(x => x.AudioUrl != null);
        RuleFor(x => x.Answers).Must(a => a.Count() == 4 && a.Count(x => x.IsCorrect) == 1 && a.All(x => !string.IsNullOrWhiteSpace(x.Text)));
    }
}

public class UpdateToeicQuestionPart1Endpoint(IMediator mediator)
    : Endpoint<UpdateToeicQuestionPart1Request, Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put("/api/toeic/toeic-question-part1s/{id}");
        Tags("Toeic.Part1");
    }

    public override async Task<Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateToeicQuestionPart1Request req, CancellationToken ct)
    {
        var command = new UpdateToeicQuestionPart1Command(
            req.Id,
            req.ImageUrl,
            req.AudioUrl,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Answers.Select(a => new CreateToeicPart1AnswerInput(a.Text, a.IsCorrect)).ToList());

        var result = await mediator.Send(command, ct);
        return result.ToUpdateResult(() => (object)new { });
    }
}
