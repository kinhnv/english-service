using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicSessionsByTagIdSpec : Specification<ToeicSession>
{
    public ToeicSessionsByTagIdSpec(TagId toeicTagId)
    {
        Query.Where(s => s.ToeicSessionTags.Any(st => st.TagId == toeicTagId));
    }
}
