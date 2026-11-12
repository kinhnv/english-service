namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicTalkPart4sByIdempotencyKeysSpec : Specification<ToeicTalkPart4>
{
    public ToeicTalkPart4sByIdempotencyKeysSpec(IEnumerable<string> keys)
    {
        Query.Where(p => keys.Contains(p.IdempotencyKey));
    }
}
