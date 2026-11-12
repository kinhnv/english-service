using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicPassagePart6sByTagIdSpec : Specification<ToeicPassagePart6>
{
    public ToeicPassagePart6sByTagIdSpec(TagId toeicTagId)
    {
        Query.Where(p => p.ToeicPart6Tags.Any(t => t.TagId == toeicTagId));
    }
}
