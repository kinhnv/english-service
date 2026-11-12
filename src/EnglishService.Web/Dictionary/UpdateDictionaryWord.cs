using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.UseCases.Dictionary;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Dictionary;

public record UpdateDictionaryWordRequest
{
    public const string Route = "/api/dictionary/words/{Id}";
    [FromRoute] public int Id { get; set; }
    public string Word { get; set; } = string.Empty;
    public string WordType { get; set; } = string.Empty;
    public string? Pronunciation { get; set; }
    public string VietnameseMeaning { get; set; } = string.Empty;
    public int? RootWordId { get; set; }
    public IReadOnlyList<int> TagIds { get; set; } = [];
}

public class UpdateDictionaryWordValidator : Validator<UpdateDictionaryWordRequest>
{
    public UpdateDictionaryWordValidator()
    {
        RuleFor(x => x.Word).NotEmpty().MaximumLength(100);
        RuleFor(x => x.WordType).NotEmpty()
            .Must(value => WordType.List.Any(wt => wt.Name == value))
            .WithMessage($"WordType must be one of: {string.Join(", ", WordType.List.Select(wt => wt.Name))}");
        RuleFor(x => x.VietnameseMeaning).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Pronunciation).MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Pronunciation));
    }
}

public class UpdateDictionaryWord(IMediator mediator)
    : Endpoint<UpdateDictionaryWordRequest, Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Put(UpdateDictionaryWordRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Results<Ok<object>, NotFound, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(UpdateDictionaryWordRequest req, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(
                new UpdateDictionaryWordCommand(
                    DictionaryWordId.From(req.Id),
                    req.Word,
                    req.WordType,
                    req.Pronunciation,
                    req.VietnameseMeaning,
                    req.RootWordId,
                    req.TagIds), ct);
            return result.ToUpdateResult(() => (object)null!);
        }
        catch (DbUpdateException)
        {
            return TypedResults.Problem(detail: "Duplicate word entry", statusCode: StatusCodes.Status409Conflict);
        }
    }
}
