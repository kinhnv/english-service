namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart : SmartEnum<ToeicPart>
{
    public static readonly ToeicPart Part1 = new(nameof(Part1), 1);
    public static readonly ToeicPart Part2 = new(nameof(Part2), 2);
    public static readonly ToeicPart Part3 = new(nameof(Part3), 3);
    public static readonly ToeicPart Part4 = new(nameof(Part4), 4);
    public static readonly ToeicPart Part5 = new(nameof(Part5), 5);
    public static readonly ToeicPart Part6 = new(nameof(Part6), 6);
    public static readonly ToeicPart Part7 = new(nameof(Part7), 7);

    protected ToeicPart(string name, int value) : base(name, value) { }
}
