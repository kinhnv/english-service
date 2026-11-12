using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.Web.Toeic.Part5;

public record GetRandomQuestionsRequest
{
    public string? Tags { get; set; }
    public int Count { get; set; } = 20;
}

public record GetRandomQuestionsResponse(IEnumerable<ToeicQuestionPart5WithAnswersDto> Questions);

public class GetRandomQuestionsValidator : Validator<GetRandomQuestionsRequest>
{
    public GetRandomQuestionsValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).LessThanOrEqualTo(100);
    }
}

public class GetRandomQuestionsEndpoint(IMediator mediator)
    : Endpoint<GetRandomQuestionsRequest, Results<Ok<GetRandomQuestionsResponse>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-question-part5s/random");
        Tags("Toeic.Part5");
    }

    public override async Task<Results<Ok<GetRandomQuestionsResponse>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(GetRandomQuestionsRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new GetRandomToeicQuestionPart5sQuery(tagIds ?? [], req.Count), ct);
        return TypedResults.Ok(new GetRandomQuestionsResponse(result.Value));
    }
}
