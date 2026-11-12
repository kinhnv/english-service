using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part4;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part4;

public record GetRandomToeicTalkPart4sRequest
{
    public string? Tags { get; set; }
    public int Count { get; set; } = 5;
}

public class GetRandomToeicTalkPart4sValidator : Validator<GetRandomToeicTalkPart4sRequest>
{
    public GetRandomToeicTalkPart4sValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).LessThanOrEqualTo(20);
    }
}

public class GetRandomToeicTalkPart4sEndpoint(IMediator mediator)
    : Endpoint<GetRandomToeicTalkPart4sRequest, Ok<List<ToeicTalkPart4WithQuestionsDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-talk-part4s/random");
        Tags("Toeic.Part4");
    }

    public override async Task<Ok<List<ToeicTalkPart4WithQuestionsDto>>> ExecuteAsync(
        GetRandomToeicTalkPart4sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new GetRandomToeicTalkPart4sQuery(tagIds ?? [], req.Count), ct);
        return result.ToOkOnlyResult(talks => talks);
    }
}
