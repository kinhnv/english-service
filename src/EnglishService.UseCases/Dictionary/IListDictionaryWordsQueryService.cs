namespace EnglishService.UseCases.Dictionary;

public interface IListDictionaryWordsQueryService
{
  Task<PagedList<DictionaryWordListItemDto>> ListAsync(ListDictionaryWordsRequest request, CancellationToken ct);
}

public record ListDictionaryWordsRequest(string? Search, int? TagId, string? WordType, int Page, int Take);

public record DictionaryWordListItemDto(int Id, string Word, string WordType, string? Pronunciation, string VietnameseMeaning, int? RootWordId, string? RootWord, IReadOnlyList<DictionaryWordTagDto> Tags);

public record DictionaryWordTagDto(int Id, string Name);
