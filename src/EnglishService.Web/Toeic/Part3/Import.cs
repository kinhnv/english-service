using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part3;

namespace EnglishService.Web.Toeic.Part3;

public record AnswerPart3ImportItem(string Text, bool IsCorrect);

public record QuestionPart3ImportItem(int OrderIndex, string QuestionText, string? Explanation, IEnumerable<AnswerPart3ImportItem> Answers);

public record ConversationPart3ImportRequestItem
{
    public string? AudioUrl { get; set; }
    public string ConversationText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public string[] Tags { get; set; } = [];
    public IEnumerable<QuestionPart3ImportItem> Questions { get; set; } = [];
}

public record ImportToeicConversationPart3sRequest
{
    public bool SkipErrors { get; set; }
    public IEnumerable<ConversationPart3ImportRequestItem> Conversations { get; set; } = [];
}

public record ImportToeicConversationPart3sResponse(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ToeicConversationPart3DetailDto> ImportedConversations);

public class ImportToeicConversationPart3sEndpoint(IMediator mediator)
    : Endpoint<ImportToeicConversationPart3sRequest, Results<Ok<ImportToeicConversationPart3sResponse>, UnprocessableEntity<ImportToeicConversationPart3sResponse>, ValidationProblem>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-conversation-part3s/import");
        Tags("Toeic.Part3");
    }

    public override async Task<Results<Ok<ImportToeicConversationPart3sResponse>, UnprocessableEntity<ImportToeicConversationPart3sResponse>, ValidationProblem>>
        ExecuteAsync(ImportToeicConversationPart3sRequest req, CancellationToken ct)
    {
        var command = new ImportToeicConversationPart3sCommand(
            req.Conversations.Select(c => new ConversationPart3ImportInput(
                c.AudioUrl,
                c.ConversationText,
                c.Explanation,
                c.Tags,
                c.Questions.Select(q => new QuestionPart3ImportInput(
                    q.OrderIndex,
                    q.QuestionText,
                    q.Explanation,
                    q.Answers.Select(a => new AnswerPart3ImportInput(a.Text, a.IsCorrect)))))),
            req.SkipErrors);

        var result = await mediator.Send(command, ct);

        if (result.IsInvalid())
        {
            var errors = result.ValidationErrors
                .Select(e => new ImportError(0, string.Empty, e.ErrorMessage));
            return TypedResults.UnprocessableEntity(new ImportToeicConversationPart3sResponse(0, 0, errors, []));
        }

        return TypedResults.Ok(new ImportToeicConversationPart3sResponse(
            result.Value.Imported,
            result.Value.Skipped,
            result.Value.Errors,
            result.Value.ImportedConversations));
    }
}
