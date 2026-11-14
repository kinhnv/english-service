using EnglishService.Core.MediaAggregate;

namespace EnglishService.UseCases.Media;

public record UploadMediaCommand(Stream FileStream, string FileName, string ContentType, string MediaType, string Part = "part1")
    : ICommand<Result<int>>;

public class UploadMediaHandler(IRepository<MediaFile> _repository)
    : ICommandHandler<UploadMediaCommand, Result<int>>
{
    public async ValueTask<Result<int>> Handle(UploadMediaCommand command, CancellationToken ct)
    {
        using var memoryStream = new MemoryStream();
        await command.FileStream.CopyToAsync(memoryStream, ct);

        var mediaFile = new MediaFile(command.FileName, command.ContentType, memoryStream.ToArray());
        var created = await _repository.AddAsync(mediaFile, ct);

        return Result.Success(created.Id.Value);
    }
}
