using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart5sByTagIdSpec : Specification<ToeicQuestionPart5>
{
    public ToeicQuestionPart5sByTagIdSpec(TagId toeicTagId)
    {
        Query.Where(q => q.ToeicQuestionPart5Tags.Any(qt => qt.TagId == toeicTagId));
    }
}
