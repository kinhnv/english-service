namespace EnglishService.Core.DictionaryWordAggregate;

public class DictionaryWord : EntityBase<DictionaryWord, DictionaryWordId>, IAggregateRoot
{
    public string Word { get; private set; }
    public WordType WordType { get; private set; }
    public string? Pronunciation { get; private set; }
    public string VietnameseMeaning { get; private set; }
    public DictionaryWordId? RootWordId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public DictionaryWord? RootWord { get; private set; }
    private readonly List<DictionaryWord> _derivedWords = [];
    public IReadOnlyList<DictionaryWord> DerivedWords => _derivedWords.AsReadOnly();

    private readonly List<DictionaryWordTag> _tags = [];
    public IReadOnlyList<DictionaryWordTag> Tags => _tags.AsReadOnly();

    public DictionaryWord(string word, WordType wordType, string? pronunciation, string vietnameseMeaning)
    {
        Word = word;
        WordType = wordType;
        Pronunciation = pronunciation;
        VietnameseMeaning = vietnameseMeaning;
        CreatedAt = DateTime.UtcNow.AddHours(7);
        UpdatedAt = DateTime.UtcNow.AddHours(7);
    }

    public DictionaryWord Update(string word, WordType wordType, string? pronunciation, string vietnameseMeaning)
    {
        Word = word;
        WordType = wordType;
        Pronunciation = pronunciation;
        VietnameseMeaning = vietnameseMeaning;
        UpdatedAt = DateTime.UtcNow.AddHours(7);
        return this;
    }

    public void SetRootWord(DictionaryWordId? rootWordId)
    {
        RootWordId = rootWordId;
    }

    public void ClearTags()
    {
        _tags.Clear();
    }

    public void AddTag(DictionaryWordTag tag)
    {
        _tags.Add(tag);
    }
}
