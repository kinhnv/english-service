using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.MediaAggregate;

[ValueObject<int>]
public readonly partial struct MediaFileId : IVogen<MediaFileId, int>
{
  private static Validation Validate(int value)
      => value > 0 ? Validation.Ok : Validation.Invalid("MediaFileId must be positive.");
}
