using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.UseCases.Dictionary;

public interface IGetDictionaryWordByIdQueryService
{
    Task<DictionaryWordDetailDto?> GetByIdAsync(DictionaryWordId id, CancellationToken ct = default);
}
