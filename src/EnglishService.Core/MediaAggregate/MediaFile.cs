namespace EnglishService.Core.MediaAggregate;

public class MediaFile : EntityBase<MediaFile, MediaFileId>, IAggregateRoot
{
  public string FileName { get; private set; }
  public string ContentType { get; private set; }
  public byte[] Data { get; private set; }
  public DateTime CreatedAt { get; private set; }

  public MediaFile(string fileName, string contentType, byte[] data)
  {
    FileName = fileName;
    ContentType = contentType;
    Data = data;
    CreatedAt = DateTime.UtcNow.AddHours(7);
  }
}
