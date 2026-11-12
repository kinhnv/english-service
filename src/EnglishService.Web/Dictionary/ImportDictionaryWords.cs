using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.Web.Dictionary;

public record ImportWordItemRequest(
    string Word,
    string WordType,
    string? Pronunciation,
    string VietnameseMeaning,
    string? RootWord,
    IReadOnlyList<string> Tags);

public record ImportDictionaryWordsRequest
{
    public const string Route = "/api/dictionary/words/import";
    public IReadOnlyList<ImportWordItemRequest> Words { get; set; } = [];
    public bool SkipErrors { get; set; }
}

public record ImportErrorItem(int Index, string Word, string WordType, string Reason);
public record ImportedWordResponse(int Id, string Word, string WordType);
public record ImportDictionaryWordsResponse(int Imported, int Skipped, IReadOnlyList<ImportErrorItem> Errors, IReadOnlyList<ImportedWordResponse> ImportedWords);

public class ImportDictionaryWords(IMediator mediator)
    : Endpoint<ImportDictionaryWordsRequest, Results<Ok<ImportDictionaryWordsResponse>, UnprocessableEntity<ImportDictionaryWordsResponse>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post(ImportDictionaryWordsRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Results<Ok<ImportDictionaryWordsResponse>, UnprocessableEntity<ImportDictionaryWordsResponse>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(ImportDictionaryWordsRequest req, CancellationToken ct)
    {
        var words = req.Words.Select(w => new ImportWordItem(
            w.Word,
            w.WordType,
            w.Pronunciation,
            w.VietnameseMeaning,
            w.RootWord,
            w.Tags)).ToList();

        var result = await mediator.Send(new ImportDictionaryWordsCommand(words, req.SkipErrors), ct);

        if (result.Status == ResultStatus.Ok)
        {
            var response = new ImportDictionaryWordsResponse(
                result.Value.Imported,
                result.Value.Skipped,
                result.Value.Errors.Select(e => new ImportErrorItem(e.Index, e.Word, e.WordType, e.Reason)).ToList(),
                result.Value.ImportedWords.Select(w => new ImportedWordResponse(w.Id, w.Word, w.WordType)).ToList());

            if (result.Value.Errors.Any() && !req.SkipErrors)
            {
                return TypedResults.UnprocessableEntity(response);
            }

            return TypedResults.Ok(response);
        }

        if (result.Status == ResultStatus.Invalid)
        {
            return TypedResults.ValidationProblem(
                result.ValidationErrors
                    .GroupBy(e => e.Identifier ?? string.Empty)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray())
            );
        }

        return TypedResults.Problem(
            title: "Import failed",
            detail: string.Join("; ", result.Errors),
            statusCode: StatusCodes.Status400BadRequest);
    }
}
