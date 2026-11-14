using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicQuestionId : IVogen<ToeicQuestionId, int>
{
  private static Validation Validate(int value)
    => value > 0 ? Validation.Ok : Validation.Invalid("ToeicQuestionId must be positive.");
}
