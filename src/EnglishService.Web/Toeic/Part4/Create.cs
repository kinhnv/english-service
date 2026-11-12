using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part4;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part4;

public record AnswerPart4RequestItem(string Text, bool IsCorrect);

public record QuestionPart4RequestItem(int OrderIndex, string QuestionText, string? Explanation, IEnumerable<AnswerPart4RequestItem> Answers);

public record CreateToeicTalkPart4Request
{
    public string? AudioUrl { get; set; }
    public string TalkText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<QuestionPart4RequestItem> Questions { get; set; } = [];
}

public record CreateToeicTalkPart4Response(int Id);

public class CreateToeicTalkPart4Validator : Validator<CreateToeicTalkPart4Request>
{
    public CreateToeicTalkPart4Validator()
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

public class CreateToeicTalkPart4Endpoint(IMediator mediator)
    : Endpoint<CreateToeicTalkPart4Request, Results<Created<CreateToeicTalkPart4Response>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-talk-part4s");
        Tags("Toeic.Part4");
    }

    public override async Task<Results<Created<CreateToeicTalkPart4Response>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateToeicTalkPart4Request req, CancellationToken ct)
    {
        var command = new CreateToeicTalkPart4Command(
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
        return result.ToCreatedResult(
            id => $"/api/toeic/toeic-talk-part4s/{id.Value}",
            id => new CreateToeicTalkPart4Response(id.Value));
    }
}
