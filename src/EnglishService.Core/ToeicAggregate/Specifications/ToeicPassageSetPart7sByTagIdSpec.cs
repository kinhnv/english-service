using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicPassageSetPart7sByTagIdSpec : Specification<ToeicPassageSetPart7>
{
    public ToeicPassageSetPart7sByTagIdSpec(TagId toeicTagId)
    {
        Query.Where(p => p.ToeicPart7Tags.Any(t => t.TagId == toeicTagId));
    }
}
