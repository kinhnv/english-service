using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part4;

namespace EnglishService.Web.Toeic.Part4;

public record AnswerPart4ImportItem(string Text, bool IsCorrect);

public record QuestionPart4ImportItem(int OrderIndex, string QuestionText, string? Explanation, IEnumerable<AnswerPart4ImportItem> Answers);

public record TalkPart4ImportRequestItem
{
    public string? AudioUrl { get; set; }
    public string TalkText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public string[] Tags { get; set; } = [];
    public IEnumerable<QuestionPart4ImportItem> Questions { get; set; } = [];
}

public record ImportToeicTalkPart4sRequest
{
    public bool SkipErrors { get; set; }
    public IEnumerable<TalkPart4ImportRequestItem> Talks { get; set; } = [];
}

public record ImportToeicTalkPart4sResponse(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors,
    IEnumerable<ToeicTalkPart4DetailDto> ImportedTalks);

public class ImportToeicTalkPart4sEndpoint(IMediator mediator)
    : Endpoint<ImportToeicTalkPart4sRequest, Results<Ok<ImportToeicTalkPart4sResponse>, UnprocessableEntity<ImportToeicTalkPart4sResponse>, ValidationProblem>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-talk-part4s/import");
        Tags("Toeic.Part4");
    }

    public override async Task<Results<Ok<ImportToeicTalkPart4sResponse>, UnprocessableEntity<ImportToeicTalkPart4sResponse>, ValidationProblem>>
        ExecuteAsync(ImportToeicTalkPart4sRequest req, CancellationToken ct)
    {
        var command = new ImportToeicTalkPart4sCommand(
            req.Talks.Select(t => new TalkPart4ImportInput(
                t.AudioUrl,
                t.TalkText,
                t.Explanation,
                t.Tags,
                t.Questions.Select(q => new QuestionPart4ImportInput(
                    q.OrderIndex,
                    q.QuestionText,
                    q.Explanation,
                    q.Answers.Select(a => new AnswerPart4Input(a.Text, a.IsCorrect)))))),
            req.SkipErrors);

        var result = await mediator.Send(command, ct);

        if (result.IsInvalid())
        {
            var errors = result.ValidationErrors
                .Select(e => new ImportError(0, string.Empty, e.ErrorMessage));
            return TypedResults.UnprocessableEntity(new ImportToeicTalkPart4sResponse(0, 0, errors, []));
        }

        return TypedResults.Ok(new ImportToeicTalkPart4sResponse(
            result.Value.Imported,
            result.Value.Skipped,
            result.Value.Errors,
            result.Value.ImportedTalks));
    }
}
