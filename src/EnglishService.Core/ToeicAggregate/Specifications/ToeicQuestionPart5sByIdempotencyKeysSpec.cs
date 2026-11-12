namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart5sByIdempotencyKeysSpec : Specification<ToeicQuestionPart5>
{
    public ToeicQuestionPart5sByIdempotencyKeysSpec(IEnumerable<string> keys)
    {
        Query.Where(q => keys.Contains(q.IdempotencyKey));
    }
}
