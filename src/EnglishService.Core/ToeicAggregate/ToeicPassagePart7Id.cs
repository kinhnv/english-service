using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicPassagePart7Id : IVogen<ToeicPassagePart7Id, int>
{
    private static Validation Validate(int value)
        => value > 0 ? Validation.Ok : Validation.Invalid("ToeicPassagePart7Id must be positive.");
}
