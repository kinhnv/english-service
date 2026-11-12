namespace EnglishService.Core.DictionaryWordAggregate;

public class WordType : SmartEnum<WordType>
{
    public static readonly WordType Noun         = new(nameof(Noun),         1);
    public static readonly WordType Verb         = new(nameof(Verb),         2);
    public static readonly WordType Adjective    = new(nameof(Adjective),    3);
    public static readonly WordType Adverb       = new(nameof(Adverb),       4);
    public static readonly WordType Preposition  = new(nameof(Preposition),  5);
    public static readonly WordType Conjunction  = new(nameof(Conjunction),  6);
    public static readonly WordType Pronoun      = new(nameof(Pronoun),      7);
    public static readonly WordType Interjection = new(nameof(Interjection), 8);
    public static readonly WordType Phrase       = new(nameof(Phrase),       9);
    public static readonly WordType Idiom        = new(nameof(Idiom),       10);

    protected WordType(string name, int value) : base(name, value) { }
}
