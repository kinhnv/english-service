namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart2sByIdempotencyKeysSpec : Specification<ToeicQuestionPart2>
{
    public ToeicQuestionPart2sByIdempotencyKeysSpec(IEnumerable<string> keys)
    {
        Query.Where(q => keys.Contains(q.IdempotencyKey));
    }
}
