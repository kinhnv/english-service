namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicPassageSetPart7sByIdempotencyKeysSpec : Specification<ToeicPassageSetPart7>
{
    public ToeicPassageSetPart7sByIdempotencyKeysSpec(IEnumerable<string> keys)
    {
        Query.Where(s => keys.Contains(s.IdempotencyKey));
    }
}
