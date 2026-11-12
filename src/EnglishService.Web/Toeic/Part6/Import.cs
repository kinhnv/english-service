using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part6;

namespace EnglishService.Web.Toeic.Part6;

public record PassagePart6ImportRequestItem
{
    public string? PassageTitle { get; set; }
    public string PassageText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public string[] Tags { get; set; } = [];
    public IEnumerable<QuestionPart6RequestItem> Questions { get; set; } = [];
}

public record ImportToeicPassagePart6sRequest
{
    public bool SkipErrors { get; set; }
    public IEnumerable<PassagePart6ImportRequestItem> Passages { get; set; } = [];
}

public record ImportToeicPassagePart6sResponse(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ToeicPassagePart6DetailDto> ImportedPassages);

public class ImportToeicPassagePart6sEndpoint(IMediator mediator)
    : Endpoint<ImportToeicPassagePart6sRequest, Results<Ok<ImportToeicPassagePart6sResponse>, UnprocessableEntity<ImportToeicPassagePart6sResponse>, ValidationProblem>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-passage-part6s/import");
        Tags("Toeic.Part6");
    }

    public override async Task<Results<Ok<ImportToeicPassagePart6sResponse>, UnprocessableEntity<ImportToeicPassagePart6sResponse>, ValidationProblem>>
        ExecuteAsync(ImportToeicPassagePart6sRequest req, CancellationToken ct)
    {
        var command = new ImportToeicPassagePart6sCommand(
            req.Passages.Select(p => new PassagePart6ImportInput(
                p.PassageTitle,
                p.PassageText,
                p.Explanation,
                p.Tags,
                p.Questions.Select(q => new QuestionPart6Input(
                    q.OrderIndex,
                    q.Explanation,
                    q.Answers.Select(a => new AnswerPart6Input(a.Text, a.IsCorrect)))))),
            req.SkipErrors);

        var result = await mediator.Send(command, ct);

        if (result.IsInvalid())
        {
            var errors = result.ValidationErrors
                .Select(e => new ImportError(0, string.Empty, e.ErrorMessage));
            return TypedResults.UnprocessableEntity(new ImportToeicPassagePart6sResponse(0, 0, errors, []));
        }

        return TypedResults.Ok(new ImportToeicPassagePart6sResponse(
            result.Value.Imported,
            result.Value.Skipped,
            result.Value.Errors,
            result.Value.ImportedPassages));
    }
}
