namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart5sByIdsSpec : Specification<ToeicQuestionPart5>
{
    public ToeicQuestionPart5sByIdsSpec(IEnumerable<ToeicQuestionPart5Id> questionIds)
    {
        Query.Where(q => questionIds.Contains(q.Id));
        Query.Include(q => q.Answers);
    }
}
