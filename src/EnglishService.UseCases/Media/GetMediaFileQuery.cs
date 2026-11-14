using EnglishService.Core.MediaAggregate;

namespace EnglishService.UseCases.Media;

public record GetMediaFileQuery(MediaFileId Id) : IQuery<Result<MediaFile>>;

public class GetMediaFileHandler(IReadRepository<MediaFile> _repository)
    : IQueryHandler<GetMediaFileQuery, Result<MediaFile>>
{
    public async ValueTask<Result<MediaFile>> Handle(GetMediaFileQuery request, CancellationToken ct)
    {
        var mediaFile = await _repository.GetByIdAsync(request.Id, ct);
        if (mediaFile is null) return Result.NotFound();
        return Result.Success(mediaFile);
    }
}
