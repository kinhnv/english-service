using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part2;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part2;

public record AnswerInputRequest(string Text, bool IsCorrect);

public record CreateToeicQuestionPart2Request
{
    public string? AudioUrl { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<AnswerInputRequest> Answers { get; set; } = [];
}

public record CreateToeicQuestionPart2Response(int Id);

public class CreateToeicQuestionPart2Validator : Validator<CreateToeicQuestionPart2Request>
{
    public CreateToeicQuestionPart2Validator()
    {
        RuleFor(x => x.AudioUrl).MaximumLength(500).When(x => x.AudioUrl != null);
        RuleFor(x => x.QuestionText).NotEmpty();
        RuleFor(x => x.Answers)
            .Must(a => a.Count() == 3 && a.Count(x => x.IsCorrect) == 1)
            .Must(a => a.All(x => !string.IsNullOrWhiteSpace(x.Text)));
    }
}

public class CreateToeicQuestionPart2Endpoint(IMediator mediator)
    : Endpoint<CreateToeicQuestionPart2Request, Results<Created<CreateToeicQuestionPart2Response>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-question-part2s");
        Tags("Toeic.Part2");
    }

    public override async Task<Results<Created<CreateToeicQuestionPart2Response>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateToeicQuestionPart2Request req, CancellationToken ct)
    {
        var command = new CreateToeicQuestionPart2Command(
            req.AudioUrl,
            req.QuestionText,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Answers.Select(a => new CreateToeicPart2AnswerDto(a.Text, a.IsCorrect)).ToList());

        var result = await mediator.Send(command, ct);
        return result.ToCreatedResult(
            id => $"/api/toeic/toeic-question-part2s/{id.Value}",
            id => new CreateToeicQuestionPart2Response(id.Value));
    }
}
