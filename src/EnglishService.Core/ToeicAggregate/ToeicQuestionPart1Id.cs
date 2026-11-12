using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicQuestionPart1Id : IVogen<ToeicQuestionPart1Id, int>
{
  private static Validation Validate(int value)
      => value > 0 ? Validation.Ok : Validation.Invalid("ToeicQuestionPart1Id must be positive.");
}
