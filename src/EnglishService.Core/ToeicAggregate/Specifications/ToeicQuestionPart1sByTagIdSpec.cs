using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart1sByTagIdSpec : Specification<ToeicQuestionPart1>
{
    public ToeicQuestionPart1sByTagIdSpec(TagId toeicTagId)
    {
        Query.Where(q => q.ToeicQuestionPart1Tags.Any(qt => qt.TagId == toeicTagId));
    }
}
