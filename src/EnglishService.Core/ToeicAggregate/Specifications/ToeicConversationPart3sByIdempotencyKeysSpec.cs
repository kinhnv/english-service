namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicConversationPart3sByIdempotencyKeysSpec : Specification<ToeicConversationPart3>
{
    public ToeicConversationPart3sByIdempotencyKeysSpec(IEnumerable<string> keys)
    {
        Query.Where(c => keys.Contains(c.IdempotencyKey));
    }
}
