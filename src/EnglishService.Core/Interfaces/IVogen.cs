namespace EnglishService.Core.Interfaces;

public interface IVogen<TSelf, TPrimitive>
    where TSelf : struct
{
    static abstract TSelf From(TPrimitive value);
    TPrimitive Value { get; }
}
