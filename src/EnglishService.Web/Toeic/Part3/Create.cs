using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part3;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part3;

public record CreateToeicPart3AnswerItemInput(string Text, bool IsCorrect);

public record CreateToeicPart3QuestionItemInput(string QuestionText, string? Explanation, List<CreateToeicPart3AnswerItemInput> Answers);

public record CreateToeicConversationPart3Request
{
    public string? AudioUrl { get; set; }
    public string ConversationText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int[] TagIds { get; set; } = [];
    public int[] KnowledgeTopicIds { get; set; } = [];
    public IEnumerable<CreateToeicPart3QuestionItemInput> Questions { get; set; } = [];
}

public record CreateToeicConversationPart3Response(int Id);

public class CreateToeicConversationPart3Validator : Validator<CreateToeicConversationPart3Request>
{
    public CreateToeicConversationPart3Validator()
    {
        RuleFor(x => x.AudioUrl).MaximumLength(500).When(x => x.AudioUrl != null);
        RuleFor(x => x.ConversationText).NotEmpty();
        RuleFor(x => x.Questions)
            .Must(q => q.Count() >= 3)
            .Must(q => q.All(x => x.Answers.Count == 4 && x.Answers.Count(a => a.IsCorrect) == 1));
    }
}

public class CreateToeicConversationPart3Endpoint(IMediator mediator)
    : Endpoint<CreateToeicConversationPart3Request, Results<Created<CreateToeicConversationPart3Response>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-conversation-part3s");
        Tags("Toeic.Part3");
    }

    public override async Task<Results<Created<CreateToeicConversationPart3Response>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateToeicConversationPart3Request req, CancellationToken ct)
    {
        var command = new CreateToeicConversationPart3Command(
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
        return result.ToCreatedResult(
            id => $"/api/toeic/toeic-conversation-part3s/{id.Value}",
            id => new CreateToeicConversationPart3Response(id.Value));
    }
}
