using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.UseCases.Dictionary;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Dictionary;

public record DeleteDictionaryWordRequest
{
    public const string Route = "/api/dictionary/words/{Id}";
    [FromRoute] public int Id { get; set; }
}

public class DeleteDictionaryWord(IMediator mediator)
    : Endpoint<DeleteDictionaryWordRequest, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete(DeleteDictionaryWordRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>>
        ExecuteAsync(DeleteDictionaryWordRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(
            new DeleteDictionaryWordCommand(DictionaryWordId.From(req.Id)), ct);

        return result.ToDeleteResult();
    }
}
