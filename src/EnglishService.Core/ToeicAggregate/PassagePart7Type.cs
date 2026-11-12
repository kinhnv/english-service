namespace EnglishService.Core.ToeicAggregate;

public class PassagePart7Type : SmartEnum<PassagePart7Type>
{
    public static readonly PassagePart7Type Email = new(nameof(Email), 1);
    public static readonly PassagePart7Type Letter = new(nameof(Letter), 2);
    public static readonly PassagePart7Type Memo = new(nameof(Memo), 3);
    public static readonly PassagePart7Type Notice = new(nameof(Notice), 4);
    public static readonly PassagePart7Type Advertisement = new(nameof(Advertisement), 5);
    public static readonly PassagePart7Type Article = new(nameof(Article), 6);
    public static readonly PassagePart7Type WebPage = new(nameof(WebPage), 7);
    public static readonly PassagePart7Type Chat = new(nameof(Chat), 8);

    protected PassagePart7Type(string name, int value) : base(name, value) { }
}
