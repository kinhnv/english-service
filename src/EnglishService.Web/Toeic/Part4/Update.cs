using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part4;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part4;

public record UpdateToeicTalkPart4Request
{
    public int Id { get; set; }
    public string? AudioUrl { get; set; }
    public string TalkText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<QuestionPart4RequestItem> Questions { get; set; } = [];
}

public class UpdateToeicTalkPart4Validator : Validator<UpdateToeicTalkPart4Request>
{
    public UpdateToeicTalkPart4Validator()
    {
        RuleFor(x => x.TalkText).NotEmpty();
        RuleFor(x => x.Questions).Must(q => q.Count() == 3);
        RuleForEach(x => x.Questions).ChildRules(q =>
        {
            q.RuleFor(x => x.Answers).Must(a => a.Count() == 4);
            q.RuleFor(x => x.Answers).Must(a => a.Count(x => x.IsCorrect) == 1);
        });
    }
}

public class UpdateToeicTalkPart4Endpoint(IMediator mediator)
    : Endpoint<UpdateToeicTalkPart4Request, Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put("/api/toeic/toeic-talk-part4s/{Id}");
        Tags("Toeic.Part4");
    }

    public override async Task<Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateToeicTalkPart4Request req, CancellationToken ct)
    {
        var command = new UpdateToeicTalkPart4Command(
            req.Id,
            req.AudioUrl,
            req.TalkText,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Questions.Select(q => new QuestionPart4Input(
                q.OrderIndex,
                q.QuestionText,
                q.Explanation,
                q.Answers.Select(a => new AnswerPart4Input(a.Text, a.IsCorrect)))));

        var result = await mediator.Send(command, ct);
        return result.ToUpdateResult(() => (object)new { });
    }
}
