using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicPart6AnswerId : IVogen<ToeicPart6AnswerId, int>
{
    private static Validation Validate(int value)
        => value > 0 ? Validation.Ok : Validation.Invalid("ToeicPart6AnswerId must be positive.");
}
