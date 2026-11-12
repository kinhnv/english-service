using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.ToeicAggregate;

[ValueObject<int>]
public readonly partial struct ToeicQuestionPart7Id : IVogen<ToeicQuestionPart7Id, int>
{
    private static Validation Validate(int value)
        => value > 0 ? Validation.Ok : Validation.Invalid("ToeicQuestionPart7Id must be positive.");
}
