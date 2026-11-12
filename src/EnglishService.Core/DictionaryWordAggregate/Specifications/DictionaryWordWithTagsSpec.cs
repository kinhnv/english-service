namespace EnglishService.Core.DictionaryWordAggregate.Specifications;

public class DictionaryWordWithTagsSpec : SingleResultSpecification<DictionaryWord>
{
    public DictionaryWordWithTagsSpec(DictionaryWordId id)
    {
        Query.Where(w => w.Id == id)
             .Include(w => w.Tags);
    }
}
