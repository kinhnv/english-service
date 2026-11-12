using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.UseCases.Dictionary;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Dictionary;

public record CreateDictionaryWordRequest
{
    public const string Route = "/api/dictionary/words";
    public string Word { get; set; } = string.Empty;
    public string WordType { get; set; } = string.Empty;
    public string? Pronunciation { get; set; }
    public string VietnameseMeaning { get; set; } = string.Empty;
    public int? RootWordId { get; set; }
    public IReadOnlyList<int> TagIds { get; set; } = [];
}

public record CreateDictionaryWordResponse(int Id);

public class CreateDictionaryWordValidator : Validator<CreateDictionaryWordRequest>
{
    public CreateDictionaryWordValidator()
    {
        RuleFor(x => x.Word).NotEmpty().MaximumLength(100);
        RuleFor(x => x.WordType).NotEmpty()
            .Must(value => WordType.List.Any(wt => wt.Name == value))
            .WithMessage($"WordType must be one of: {string.Join(", ", WordType.List.Select(wt => wt.Name))}");
        RuleFor(x => x.VietnameseMeaning).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Pronunciation).MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Pronunciation));
    }
}

public class CreateDictionaryWord(IMediator mediator)
    : Endpoint<CreateDictionaryWordRequest, Results<Created<CreateDictionaryWordResponse>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post(CreateDictionaryWordRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Results<Created<CreateDictionaryWordResponse>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(CreateDictionaryWordRequest req, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(
                new CreateDictionaryWordCommand(
                    req.Word,
                    req.WordType,
                    req.Pronunciation,
                    req.VietnameseMeaning,
                    req.RootWordId,
                    req.TagIds), ct);
            return result.ToCreatedResult(
                id => $"/api/dictionary/words/{id.Value}",
                id => new CreateDictionaryWordResponse(id.Value));
        }
        catch (DbUpdateException)
        {
            return TypedResults.Problem(detail: "Word already exists", statusCode: StatusCodes.Status409Conflict);
        }
    }
}
