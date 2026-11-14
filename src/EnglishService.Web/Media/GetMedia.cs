using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.Core.MediaAggregate;
using EnglishService.UseCases.Media;

namespace EnglishService.Web.Media;

public record GetMediaRequest
{
    public int Id { get; set; }
}

public class GetMediaEndpoint(IMediator mediator)
    : Endpoint<GetMediaRequest, Results<FileContentHttpResult, NotFound>>
{
    public override void Configure()
    {
        Get("/api/media/{Id}");
        Tags("Media");
        AllowAnonymous();
    }

    public override async Task<Results<FileContentHttpResult, NotFound>> ExecuteAsync(GetMediaRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMediaFileQuery(MediaFileId.From(req.Id)), ct);
        if (!result.IsSuccess)
            return TypedResults.NotFound();

        var file = result.Value;
        return TypedResults.File(file.Data, file.ContentType, enableRangeProcessing: true);
    }
}
