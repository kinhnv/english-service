namespace EnglishService.Core.DictionaryQuizSessionAggregate;

public class DictionaryQuizMode : SmartEnum<DictionaryQuizMode>
{
    public static readonly DictionaryQuizMode MultipleChoice = new("multiple_choice", 1);
    public static readonly DictionaryQuizMode Dictation = new("dictation", 2);
    public static readonly DictionaryQuizMode WordTypeChoice = new("word_type_choice", 3);
    public static readonly DictionaryQuizMode PronunciationChoice = new("pronunciation_choice", 4);
    public static readonly DictionaryQuizMode ListeningChoice = new("listening_choice", 5);

    protected DictionaryQuizMode(string name, int value) : base(name, value) { }
}
