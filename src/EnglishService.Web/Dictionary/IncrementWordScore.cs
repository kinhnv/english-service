using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.UseCases.Dictionary.IncrementWordScore;

namespace EnglishService.Web.Dictionary;

public class IncrementWordScoreRequest
{
    public const string Route = "/api/dictionary/words/{id}/score";
    [FromRoute] public int Id { get; set; }
    public bool IsCorrect { get; set; } = true;
}

public class IncrementWordScore(IMediator mediator)
    : Endpoint<IncrementWordScoreRequest, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Patch(IncrementWordScoreRequest.Route);
        Tags("Dictionary");
        Options(x => x.Accepts<IncrementWordScoreRequest>());
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(IncrementWordScoreRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(
            new IncrementWordScoreCommand(DictionaryWordId.From(req.Id), req.IsCorrect), ct);

        if (result.Status == ResultStatus.NotFound)
            return TypedResults.NotFound();

        return TypedResults.NoContent();
    }
}
