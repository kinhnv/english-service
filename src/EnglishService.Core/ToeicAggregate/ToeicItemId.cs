using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicItemId : IVogen<ToeicItemId, int>
{
  private static Validation Validate(int value)
    => value > 0 ? Validation.Ok : Validation.Invalid("ToeicItemId must be positive.");
}
