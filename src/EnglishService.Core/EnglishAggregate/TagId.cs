using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.EnglishAggregate;

[ValueObject<int>]
public readonly partial struct TagId : IVogen<TagId, int>
{
  private static Validation Validate(int value)
      => value > 0 ? Validation.Ok : Validation.Invalid("TagId must be positive.");
}
