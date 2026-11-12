using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicQuestionPart3Id : IVogen<ToeicQuestionPart3Id, int>
{
  private static Validation Validate(int value)
      => value > 0 ? Validation.Ok : Validation.Invalid("ToeicQuestionPart3Id must be positive.");
}
