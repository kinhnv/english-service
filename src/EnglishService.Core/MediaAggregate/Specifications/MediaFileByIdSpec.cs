namespace EnglishService.Core.MediaAggregate.Specifications;

/// <summary>Use with AnyAsync to check existence without loading the file bytes.</summary>
public class MediaFileByIdSpec : Specification<MediaFile>
{
  public MediaFileByIdSpec(MediaFileId id)
  {
    Query.Where(m => m.Id == id);
  }
}
