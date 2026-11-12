using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.UserAggregate;

[ValueObject<int>]
public readonly partial struct UserId : IVogen<UserId, int>
{
    private static Validation Validate(int value)
        => value > 0 ? Validation.Ok : Validation.Invalid("UserId must be positive.");
}
