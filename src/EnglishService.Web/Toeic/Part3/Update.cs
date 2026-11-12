using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.UseCases.Toeic.Part3;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part3;

public record UpdateToeicConversationPart3Request
{
    [FromRoute] public int Id { get; set; }
    public string? AudioUrl { get; set; }
    public string ConversationText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<CreateToeicPart3QuestionItemInput> Questions { get; set; } = [];
}

public class UpdateToeicConversationPart3Validator : Validator<UpdateToeicConversationPart3Request>
{
    public UpdateToeicConversationPart3Validator()
    {
        RuleFor(x => x.AudioUrl).MaximumLength(500).When(x => x.AudioUrl != null);
        RuleFor(x => x.ConversationText).NotEmpty();
        RuleFor(x => x.Questions)
            .Must(q => q.Count() >= 3)
            .Must(q => q.All(x => x.Answers.Count == 4 && x.Answers.Count(a => a.IsCorrect) == 1));
    }
}

public class UpdateToeicConversationPart3Endpoint(IMediator mediator)
    : Endpoint<UpdateToeicConversationPart3Request, Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put("/api/toeic/toeic-conversation-part3s/{id}");
        Tags("Toeic.Part3");
    }

    public override async Task<Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateToeicConversationPart3Request req, CancellationToken ct)
    {
        var command = new UpdateToeicConversationPart3Command(
            req.Id,
            req.AudioUrl,
            req.ConversationText,
            req.Explanation,
            req.TagIds,
            req.KnowledgeTopicIds,
            req.Questions.Select(q => new CreateToeicPart3QuestionInput(
                q.QuestionText,
                q.Explanation,
                q.Answers.Select(a => new CreateToeicPart3AnswerInput(a.Text, a.IsCorrect)).ToList()
            )).ToList());

        var result = await mediator.Send(command, ct);
        return result.ToUpdateResult(() => (object)new { });
    }
}
