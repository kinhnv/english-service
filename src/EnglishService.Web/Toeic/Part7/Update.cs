using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part7;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part7;

public record UpdateToeicPassageSetPart7Request
{
    public int Id { get; set; }
    public IEnumerable<PassagePart7RequestItem> Passages { get; set; } = [];
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<QuestionPart7RequestItem> Questions { get; set; } = [];
}

public class UpdateToeicPassageSetPart7Validator : Validator<UpdateToeicPassageSetPart7Request>
{
    public UpdateToeicPassageSetPart7Validator()
    {
        RuleFor(x => x.Passages).NotEmpty();
        RuleFor(x => x.Questions).Must(q => q.Count() is >= 2 and <= 5);
    }
}

public class UpdateToeicPassageSetPart7Endpoint(IMediator mediator)
    : Endpoint<UpdateToeicPassageSetPart7Request, Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put("/api/toeic/toeic-passage-set-part7s/{Id}");
        Tags("Toeic.Part7");
    }

    public override async Task<Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateToeicPassageSetPart7Request req, CancellationToken ct)
    {
        var command = new UpdateToeicPassageSetPart7Command(
            req.Id,
            req.Passages.Select(p => new PassagePart7Input(p.OrderIndex, p.PassageType, p.PassageTitle, p.PassageText)),
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Questions.Select(q => new QuestionPart7Input(
                q.OrderIndex,
                q.QuestionText,
                q.Explanation,
                q.Answers.Select(a => new AnswerPart7Input(a.Text, a.IsCorrect)))));

        var result = await mediator.Send(command, ct);
        return result.ToUpdateResult(() => (object)new { });
    }
}
