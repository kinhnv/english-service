using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicQuestionPart2Id : IVogen<ToeicQuestionPart2Id, int>
{
  private static Validation Validate(int value)
      => value > 0 ? Validation.Ok : Validation.Invalid("ToeicQuestionPart2Id must be positive.");
}
