using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part7;

namespace EnglishService.Web.Toeic.Part7;

public record PassageSetPart7ImportRequestItem
{
    public IEnumerable<PassagePart7RequestItem> Passages { get; set; } = [];
    public string? Explanation { get; set; }
    public string[] Tags { get; set; } = [];
    public IEnumerable<QuestionPart7RequestItem> Questions { get; set; } = [];
}

public record ImportToeicPassageSetPart7sRequest
{
    public bool SkipErrors { get; set; }
    public IEnumerable<PassageSetPart7ImportRequestItem> Sets { get; set; } = [];
}

public record ImportToeicPassageSetPart7sResponse(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ToeicPassageSetPart7DetailDto> ImportedSets);

public class ImportToeicPassageSetPart7sEndpoint(IMediator mediator)
    : Endpoint<ImportToeicPassageSetPart7sRequest, Results<Ok<ImportToeicPassageSetPart7sResponse>, UnprocessableEntity<ImportToeicPassageSetPart7sResponse>, ValidationProblem>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-passage-set-part7s/import");
        Tags("Toeic.Part7");
    }

    public override async Task<Results<Ok<ImportToeicPassageSetPart7sResponse>, UnprocessableEntity<ImportToeicPassageSetPart7sResponse>, ValidationProblem>>
        ExecuteAsync(ImportToeicPassageSetPart7sRequest req, CancellationToken ct)
    {
        var command = new ImportToeicPassageSetPart7sCommand(
            req.Sets.Select(s => new PassageSetPart7ImportInput(
                s.Passages.Select(p => new PassagePart7Input(p.OrderIndex, p.PassageType, p.PassageTitle, p.PassageText)),
                s.Explanation,
                s.Tags,
                s.Questions.Select(q => new QuestionPart7Input(
                    q.OrderIndex,
                    q.QuestionText,
                    q.Explanation,
                    q.Answers.Select(a => new AnswerPart7Input(a.Text, a.IsCorrect)))))),
            req.SkipErrors);

        var result = await mediator.Send(command, ct);

        if (result.IsInvalid())
        {
            var errors = result.ValidationErrors
                .Select(e => new ImportError(0, string.Empty, e.ErrorMessage));
            return TypedResults.UnprocessableEntity(new ImportToeicPassageSetPart7sResponse(0, 0, errors, []));
        }

        return TypedResults.Ok(new ImportToeicPassageSetPart7sResponse(
            result.Value.Imported,
            result.Value.Skipped,
            result.Value.Errors,
            result.Value.ImportedSets));
    }
}
