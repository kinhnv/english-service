using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.Web.Toeic.Part5;

public record ImportQuestionItemRequest
{
    public string Text { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public string[] Tags { get; set; } = [];
    public IEnumerable<AnswerInputRequest> Answers { get; set; } = [];
}

public record ImportToeicQuestionPart5sRequest
{
    public bool SkipErrors { get; set; }
    public IEnumerable<ImportQuestionItemRequest> Questions { get; set; } = [];
}

public record ImportToeicQuestionPart5sResponse(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ImportedToeicQuestionPart5Item> ImportedQuestions);

public class ImportToeicQuestionPart5sEndpoint(IMediator mediator)
    : Endpoint<ImportToeicQuestionPart5sRequest, Results<Ok<ImportToeicQuestionPart5sResponse>, UnprocessableEntity<ImportToeicQuestionPart5sResponse>, ValidationProblem>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-question-part5s/import");
        Tags("Toeic.Part5");
    }

    public override async Task<Results<Ok<ImportToeicQuestionPart5sResponse>, UnprocessableEntity<ImportToeicQuestionPart5sResponse>, ValidationProblem>>
        ExecuteAsync(ImportToeicQuestionPart5sRequest req, CancellationToken ct)
    {
        var command = new ImportToeicQuestionPart5sCommand(
            req.Questions.Select(q => new ImportQuestionItem(
                q.Text,
                q.Explanation,
                q.Tags,
                q.Answers.Select(a => new AnswerInput(a.Text, a.IsCorrect)))),
            req.SkipErrors);

        var result = await mediator.Send(command, ct);

        if (result.IsInvalid())
        {
            var errors = result.ValidationErrors
                .Select(e => new ImportError(0, string.Empty, e.ErrorMessage));
            return TypedResults.UnprocessableEntity(new ImportToeicQuestionPart5sResponse(0, 0, errors, []));
        }

        return TypedResults.Ok(new ImportToeicQuestionPart5sResponse(
            result.Value.Imported,
            result.Value.Skipped,
            result.Value.Errors,
            result.Value.ImportedQuestions));
    }
}
