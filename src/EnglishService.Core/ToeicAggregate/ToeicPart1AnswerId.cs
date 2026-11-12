using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicPart1AnswerId : IVogen<ToeicPart1AnswerId, int>
{
  private static Validation Validate(int value)
      => value > 0 ? Validation.Ok : Validation.Invalid("ToeicPart1AnswerId must be positive.");
}
