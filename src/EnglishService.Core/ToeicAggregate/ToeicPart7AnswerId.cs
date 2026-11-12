using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicPart7AnswerId : IVogen<ToeicPart7AnswerId, int>
{
    private static Validation Validate(int value)
        => value > 0 ? Validation.Ok : Validation.Invalid("ToeicPart7AnswerId must be positive.");
}
