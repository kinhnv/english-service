using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part6;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part6;

public record AnswerPart6RequestItem(string Text, bool IsCorrect);

public record QuestionPart6RequestItem(int OrderIndex, string? Explanation, IEnumerable<AnswerPart6RequestItem> Answers);

public record CreateToeicPassagePart6Request
{
    public string? PassageTitle { get; set; }
    public string PassageText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<QuestionPart6RequestItem> Questions { get; set; } = [];
}

public record CreateToeicPassagePart6Response(int Id);

public class CreateToeicPassagePart6Validator : Validator<CreateToeicPassagePart6Request>
{
    public CreateToeicPassagePart6Validator()
    {
        RuleFor(x => x.PassageText).NotEmpty();
        RuleFor(x => x.Questions).Must(q => q.Count() == 4);
    }
}

public class CreateToeicPassagePart6Endpoint(IMediator mediator)
    : Endpoint<CreateToeicPassagePart6Request, Results<Created<CreateToeicPassagePart6Response>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-passage-part6s");
        Tags("Toeic.Part6");
    }

    public override async Task<Results<Created<CreateToeicPassagePart6Response>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateToeicPassagePart6Request req, CancellationToken ct)
    {
        var command = new CreateToeicPassagePart6Command(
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
        return result.ToCreatedResult(
            id => $"/api/toeic/toeic-passage-part6s/{id.Value}",
            id => new CreateToeicPassagePart6Response(id.Value));
    }
}
