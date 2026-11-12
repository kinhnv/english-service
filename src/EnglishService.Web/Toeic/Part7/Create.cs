using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part7;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part7;

public record AnswerPart7RequestItem(string Text, bool IsCorrect);

public record QuestionPart7RequestItem(
    int OrderIndex,
    string QuestionText,
    string? Explanation,
    IEnumerable<AnswerPart7RequestItem> Answers
);

public record PassagePart7RequestItem(
    int OrderIndex,
    string PassageType,
    string? PassageTitle,
    string PassageText
);

public record CreateToeicPassageSetPart7Request
{
    public IEnumerable<PassagePart7RequestItem> Passages { get; set; } = [];
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<QuestionPart7RequestItem> Questions { get; set; } = [];
}

public record CreateToeicPassageSetPart7Response(int Id);

public class CreateToeicPassageSetPart7Validator : Validator<CreateToeicPassageSetPart7Request>
{
    public CreateToeicPassageSetPart7Validator()
    {
        RuleFor(x => x.Passages).NotEmpty();
        RuleFor(x => x.Questions).Must(q => q.Count() is >= 2 and <= 5);
    }
}

public class CreateToeicPassageSetPart7Endpoint(IMediator mediator)
    : Endpoint<CreateToeicPassageSetPart7Request, Results<Created<CreateToeicPassageSetPart7Response>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-passage-set-part7s");
        Tags("Toeic.Part7");
    }

    public override async Task<Results<Created<CreateToeicPassageSetPart7Response>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateToeicPassageSetPart7Request req, CancellationToken ct)
    {
        var command = new CreateToeicPassageSetPart7Command(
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
        return result.ToCreatedResult(
            id => $"/api/toeic/toeic-passage-set-part7s/{id.Value}",
            id => new CreateToeicPassageSetPart7Response(id.Value));
    }
}
