using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part2;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part2;

public class UpdateToeicPart2AnswerRequest
{
    public int? Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}

public record UpdateToeicQuestionPart2Request
{
    [FromRoute] public int Id { get; set; }
    public string? AudioUrl { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public UpdateToeicPart2AnswerRequest[] Answers { get; set; } = [];
}

public class UpdateToeicQuestionPart2Validator : Validator<UpdateToeicQuestionPart2Request>
{
    public UpdateToeicQuestionPart2Validator()
    {
        RuleFor(x => x.QuestionText).NotEmpty();
        RuleFor(x => x.Answers).Must(a => a.Length == 3 && a.Count(x => x.IsCorrect) == 1
            && a.All(x => !string.IsNullOrWhiteSpace(x.Text)));
    }
}

public class UpdateToeicQuestionPart2Endpoint(IMediator mediator)
    : Endpoint<UpdateToeicQuestionPart2Request, Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put("/api/toeic/toeic-question-part2s/{id}");
        Tags("Toeic.Part2");
    }

    public override async Task<Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateToeicQuestionPart2Request req, CancellationToken ct)
    {
        var command = new UpdateToeicQuestionPart2Command(
            req.Id,
            req.AudioUrl,
            req.QuestionText,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Answers.Select(a => new UpdateToeicPart2AnswerDto(a.Id, a.Text, a.IsCorrect)).ToList());

        var result = await mediator.Send(command, ct);
        return result.ToUpdateResult(() => (object)new { });
    }
}
