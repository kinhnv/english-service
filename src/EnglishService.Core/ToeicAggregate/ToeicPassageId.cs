using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicPassageId : IVogen<ToeicPassageId, int>
{
  private static Validation Validate(int value)
    => value > 0 ? Validation.Ok : Validation.Invalid("ToeicPassageId must be positive.");
}
