using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part2;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part2;

public record GetRandomToeicQuestionPart2sRequest
{
    public string? Tags { get; set; }
    public int Count { get; set; } = 10;
}

public class GetRandomToeicQuestionPart2sValidator : Validator<GetRandomToeicQuestionPart2sRequest>
{
    public GetRandomToeicQuestionPart2sValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).LessThanOrEqualTo(100);
    }
}

public class GetRandomToeicQuestionPart2sEndpoint(IMediator mediator)
    : Endpoint<GetRandomToeicQuestionPart2sRequest, Ok<IEnumerable<ToeicQuestionPart2WithAnswersDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part2s/random");
        Tags("Toeic.Part2");
    }

    public override async Task<Ok<IEnumerable<ToeicQuestionPart2WithAnswersDto>>> ExecuteAsync(
        GetRandomToeicQuestionPart2sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new GetRandomToeicQuestionPart2sQuery(tagIds, req.Count), ct);
        return result.ToOkOnlyResult(dto => dto);
    }
}
