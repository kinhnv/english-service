using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part1;

namespace EnglishService.Web.Toeic.Part1;

public record GetRandomToeicQuestionPart1sRequest
{
    public string? Tags { get; set; }
    public int Count { get; set; } = 20;
}

public record GetRandomToeicQuestionPart1sResponse(IEnumerable<ToeicQuestionPart1WithAnswersDto> Questions);

public class GetRandomToeicQuestionPart1sValidator : Validator<GetRandomToeicQuestionPart1sRequest>
{
    public GetRandomToeicQuestionPart1sValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).LessThanOrEqualTo(100);
    }
}

public class GetRandomToeicQuestionPart1sEndpoint(IMediator mediator)
    : Endpoint<GetRandomToeicQuestionPart1sRequest, Results<Ok<GetRandomToeicQuestionPart1sResponse>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part1s/random");
        Tags("Toeic.Part1");
    }

    public override async Task<Results<Ok<GetRandomToeicQuestionPart1sResponse>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(GetRandomToeicQuestionPart1sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new GetRandomToeicQuestionPart1sQuery(tagIds, req.Count), ct);
        return TypedResults.Ok(new GetRandomToeicQuestionPart1sResponse(result.Value));
    }
}
