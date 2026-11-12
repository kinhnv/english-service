using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part1;

namespace EnglishService.Web.Toeic.Part1;

public record ImportQuestionInput
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? AudioUrl { get; set; }
    public string? Explanation { get; set; }
    public string[] Tags { get; set; } = [];
    public List<AnswerInputRequest> Answers { get; set; } = [];
}

public record ImportToeicQuestionPart1sRequest
{
    public bool SkipErrors { get; set; }
    public List<ImportQuestionInput> Questions { get; set; } = [];
}

public record ImportToeicQuestionPart1sResponse(
    int Imported,
    int Skipped,
    IEnumerable<ImportError> Errors);

public class ImportToeicQuestionPart1sEndpoint(IMediator mediator)
    : Endpoint<ImportToeicQuestionPart1sRequest, Results<Ok<ImportToeicQuestionPart1sResponse>, UnprocessableEntity<ImportToeicQuestionPart1sResponse>, ValidationProblem>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-question-part1s/import");
        Tags("Toeic.Part1");
    }

    public override async Task<Results<Ok<ImportToeicQuestionPart1sResponse>, UnprocessableEntity<ImportToeicQuestionPart1sResponse>, ValidationProblem>>
        ExecuteAsync(ImportToeicQuestionPart1sRequest req, CancellationToken ct)
    {
        var command = new ImportToeicQuestionPart1sCommand(
            req.Questions.Select(q => new ImportToeicQuestionPart1Input(
                q.ImageUrl,
                q.AudioUrl,
                q.Explanation,
                q.Tags,
                q.Answers.Select(a => new CreateToeicPart1AnswerInput(a.Text, a.IsCorrect)).ToList())).ToList(),
            req.SkipErrors);

        var result = await mediator.Send(command, ct);

        if (result.IsInvalid())
        {
            var errors = result.ValidationErrors
                .Select(e => new ImportError(0, string.Empty, e.ErrorMessage));
            return TypedResults.UnprocessableEntity(new ImportToeicQuestionPart1sResponse(0, 0, errors));
        }

        return TypedResults.Ok(new ImportToeicQuestionPart1sResponse(
            result.Value.Imported,
            result.Value.Skipped,
            result.Value.Errors));
    }
}
