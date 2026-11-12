using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Dictionary;
using EnglishService.UseCases.Dictionary.GetDictionaryQuizSetup;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Dictionary.Quiz;

public record GetDictionaryQuizSetupRequest
{
    public const string Route = "/api/dictionary/quiz/setup";
    public int Count { get; set; } = 20;
    public int? TagId { get; set; }
    public string? WordType { get; set; }
}

public record GetDictionaryQuizSetupResponse(IReadOnlyList<FlashcardWordDto> Words);

public class GetDictionaryQuizSetupValidator : Validator<GetDictionaryQuizSetupRequest>
{
    public GetDictionaryQuizSetupValidator()
    {
        RuleFor(x => x.Count).InclusiveBetween(1, 100);
    }
}

public class GetDictionaryQuizSetup(IMediator mediator)
    : Endpoint<GetDictionaryQuizSetupRequest, Results<Ok<GetDictionaryQuizSetupResponse>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get(GetDictionaryQuizSetupRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Results<Ok<GetDictionaryQuizSetupResponse>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(GetDictionaryQuizSetupRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetDictionaryQuizSetupQuery(req.Count, req.TagId, req.WordType), ct);
        return result.ToOkOnlyResult(words => new GetDictionaryQuizSetupResponse(words));
    }
}
