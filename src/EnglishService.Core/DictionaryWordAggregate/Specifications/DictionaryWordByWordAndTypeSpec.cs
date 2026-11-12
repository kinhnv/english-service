namespace EnglishService.Core.DictionaryWordAggregate.Specifications;

public class DictionaryWordByWordAndTypeSpec : SingleResultSpecification<DictionaryWord>
{
    public DictionaryWordByWordAndTypeSpec(string word, WordType wordType)
    {
        Query.Where(w => w.Word == word && w.WordType == wordType);
    }
}
