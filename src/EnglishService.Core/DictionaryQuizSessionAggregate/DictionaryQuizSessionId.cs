using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.DictionaryQuizSessionAggregate;

[ValueObject<int>]
public readonly partial struct DictionaryQuizSessionId : IVogen<DictionaryQuizSessionId, int>
{
  private static Validation Validate(int value)
      => value > 0 ? Validation.Ok : Validation.Invalid("DictionaryQuizSessionId must be positive.");
}
