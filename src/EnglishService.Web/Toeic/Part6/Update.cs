using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part6;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part6;

public record UpdateToeicPassagePart6Request
{
    public int Id { get; set; }
    public string? PassageTitle { get; set; }
    public string PassageText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<QuestionPart6RequestItem> Questions { get; set; } = [];
}

public class UpdateToeicPassagePart6Validator : Validator<UpdateToeicPassagePart6Request>
{
    public UpdateToeicPassagePart6Validator()
    {
        RuleFor(x => x.PassageText).NotEmpty();
        RuleFor(x => x.Questions).Must(q => q.Count() == 4);
    }
}

public class UpdateToeicPassagePart6Endpoint(IMediator mediator)
    : Endpoint<UpdateToeicPassagePart6Request, Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put("/api/toeic/toeic-passage-part6s/{Id}");
        Tags("Toeic.Part6");
    }

    public override async Task<Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateToeicPassagePart6Request req, CancellationToken ct)
    {
        var command = new UpdateToeicPassagePart6Command(
            req.Id,
            req.PassageTitle,
            req.PassageText,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Questions.Select(q => new QuestionPart6Input(
                q.OrderIndex,
                q.Explanation,
                q.Answers.Select(a => new AnswerPart6Input(a.Text, a.IsCorrect)))));

        var result = await mediator.Send(command, ct);
        return result.ToUpdateResult(() => (object)new { });
    }
}
