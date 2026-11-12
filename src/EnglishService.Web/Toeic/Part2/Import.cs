using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part2;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part2;

public record ImportToeicPart2AnswerRequest
{
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}

public record ImportToeicPart2QuestionRequest
{
    public string? AudioUrl { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public string[] Tags { get; set; } = [];
    public List<ImportToeicPart2AnswerRequest> Answers { get; set; } = [];
}

public record ImportToeicQuestionPart2sRequest
{
    public bool SkipErrors { get; set; }
    public List<ImportToeicPart2QuestionRequest> Questions { get; set; } = [];
}

public class ImportToeicQuestionPart2sValidator : Validator<ImportToeicQuestionPart2sRequest>
{
    public ImportToeicQuestionPart2sValidator()
    {
        RuleFor(x => x.Questions).NotEmpty();
    }
}

public class ImportToeicQuestionPart2sEndpoint(IMediator mediator)
    : Endpoint<ImportToeicQuestionPart2sRequest, Results<Ok<ImportResult>, UnprocessableEntity<ImportResult>, ValidationProblem>>
{
    public override void Configure()
    {
        Post("/api/toeic/toeic-question-part2s/import");
        Tags("Toeic.Part2");
    }

    public override async Task<Results<Ok<ImportResult>, UnprocessableEntity<ImportResult>, ValidationProblem>>
        ExecuteAsync(ImportToeicQuestionPart2sRequest req, CancellationToken ct)
    {
        var command = new ImportToeicQuestionPart2sCommand(
            req.Questions.Select(q => new ImportToeicPart2QuestionDto(
                q.AudioUrl,
                q.QuestionText,
                q.Explanation,
                q.Tags,
                q.Answers.Select(a => new ImportToeicPart2AnswerDto(a.Text, a.IsCorrect)).ToList())).ToList(),
            req.SkipErrors);

        var result = await mediator.Send(command, ct);
        return result.ToOkOnlyResult(r => r);
    }
}
