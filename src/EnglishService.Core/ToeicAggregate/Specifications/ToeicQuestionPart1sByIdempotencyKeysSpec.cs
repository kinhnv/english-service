namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart1sByIdempotencyKeysSpec : Specification<ToeicQuestionPart1>
{
    public ToeicQuestionPart1sByIdempotencyKeysSpec(IEnumerable<string> keys)
    {
        Query.Where(q => keys.Contains(q.IdempotencyKey));
    }
}
