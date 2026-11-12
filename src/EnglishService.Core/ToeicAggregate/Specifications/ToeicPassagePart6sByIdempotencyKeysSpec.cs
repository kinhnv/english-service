namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicPassagePart6sByIdempotencyKeysSpec : Specification<ToeicPassagePart6>
{
    public ToeicPassagePart6sByIdempotencyKeysSpec(IEnumerable<string> keys)
    {
        Query.Where(p => keys.Contains(p.IdempotencyKey));
    }
}
