using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicTalkPart4sByTagIdSpec : Specification<ToeicTalkPart4>
{
    public ToeicTalkPart4sByTagIdSpec(TagId toeicTagId)
    {
        Query.Where(t => t.ToeicPart4Tags.Any(qt => qt.TagId == toeicTagId));
    }
}
