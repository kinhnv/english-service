using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Dictionary.ListDictionaryQuizSessions;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Dictionary.Quiz;

public record ListDictionaryQuizSessionsRequest
{
    public const string Route = "/api/dictionary/quiz/sessions";
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public record DictionaryQuizSessionItemResponse(int Id, DateTime StartedAt, int TotalQuestions, int CorrectCount);

public record ListDictionaryQuizSessionsResponse(
    IReadOnlyList<DictionaryQuizSessionItemResponse> Items, int TotalCount, int Page, int PageSize);

public class ListDictionaryQuizSessions(IMediator mediator)
    : Endpoint<ListDictionaryQuizSessionsRequest, Ok<ListDictionaryQuizSessionsResponse>>
{
    public override void Configure()
    {
        Get(ListDictionaryQuizSessionsRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Ok<ListDictionaryQuizSessionsResponse>>
        ExecuteAsync(ListDictionaryQuizSessionsRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(
            new ListDictionaryQuizSessionsQuery(req.Page, req.PageSize), ct);

        return result.ToOkOnlyResult(data =>
        {
            var items = data.Items
                .Select(x => new DictionaryQuizSessionItemResponse(x.Id, x.StartedAt, x.TotalQuestions, x.CorrectCount))
                .ToList();
            return new ListDictionaryQuizSessionsResponse(items, data.TotalCount, req.Page, req.PageSize);
        });
    }
}
