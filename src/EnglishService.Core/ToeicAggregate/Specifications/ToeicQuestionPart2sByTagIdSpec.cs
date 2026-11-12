using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart2sByTagIdSpec : Specification<ToeicQuestionPart2>
{
    public ToeicQuestionPart2sByTagIdSpec(TagId toeicTagId)
    {
        Query.Where(q => q.ToeicQuestionPart2Tags.Any(qt => qt.TagId == toeicTagId));
    }
}
