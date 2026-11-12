using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicConversationPart3sByTagIdSpec : Specification<ToeicConversationPart3>
{
    public ToeicConversationPart3sByTagIdSpec(TagId toeicTagId)
    {
        Query.Where(c => c.ToeicPart3Tags.Any(t => t.TagId == toeicTagId));
    }
}
