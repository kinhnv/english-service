using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.DictionaryWordAggregate.Specifications;

public class DictionaryWordsByTagIdSpec : Specification<DictionaryWord>
{
    public DictionaryWordsByTagIdSpec(TagId tagId)
    {
        Query.Where(w => w.Tags.Any(t => t.TagId == tagId));
    }
}
