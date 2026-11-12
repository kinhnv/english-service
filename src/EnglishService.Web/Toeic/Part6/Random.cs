using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part6;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part6;

public record GetRandomToeicPassagePart6sRequest
{
    public string? Tags { get; set; }
    public int Count { get; set; } = 5;
}

public class GetRandomToeicPassagePart6sValidator : Validator<GetRandomToeicPassagePart6sRequest>
{
    public GetRandomToeicPassagePart6sValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).LessThanOrEqualTo(100);
    }
}

public class GetRandomToeicPassagePart6sEndpoint(IMediator mediator)
    : Endpoint<GetRandomToeicPassagePart6sRequest, Ok<List<ToeicPassagePart6WithQuestionsDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-passage-part6s/random");
        Tags("Toeic.Part6");
    }

    public override async Task<Ok<List<ToeicPassagePart6WithQuestionsDto>>> ExecuteAsync(
        GetRandomToeicPassagePart6sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new GetRandomToeicPassagePart6sQuery(tagIds ?? [], req.Count), ct);
        return result.ToOkOnlyResult(passages => passages);
    }
}
