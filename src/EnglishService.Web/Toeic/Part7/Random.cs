using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part7;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part7;

public record GetRandomToeicPassageSetPart7sRequest
{
    public string? Tags { get; set; }
    public int Count { get; set; } = 5;
}

public class GetRandomToeicPassageSetPart7sValidator : Validator<GetRandomToeicPassageSetPart7sRequest>
{
    public GetRandomToeicPassageSetPart7sValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).LessThanOrEqualTo(100);
    }
}

public class GetRandomToeicPassageSetPart7sEndpoint(IMediator mediator)
    : Endpoint<GetRandomToeicPassageSetPart7sRequest, Ok<List<ToeicPassageSetPart7WithQuestionsDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-passage-set-part7s/random");
        Tags("Toeic.Part7");
    }

    public override async Task<Ok<List<ToeicPassageSetPart7WithQuestionsDto>>> ExecuteAsync(
        GetRandomToeicPassageSetPart7sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new GetRandomToeicPassageSetPart7sQuery(tagIds ?? [], req.Count), ct);
        return result.ToOkOnlyResult(sets => sets);
    }
}
