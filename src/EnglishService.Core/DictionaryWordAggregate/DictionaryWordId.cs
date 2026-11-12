using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.DictionaryWordAggregate;

[ValueObject<int>]
public readonly partial struct DictionaryWordId : IVogen<DictionaryWordId, int>
{
    private static Validation Validate(int value)
        => value > 0 ? Validation.Ok : Validation.Invalid("DictionaryWordId must be positive.");
}
