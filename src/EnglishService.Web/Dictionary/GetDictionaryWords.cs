using FastEndpoints;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.Web.Dictionary;

public class GetDictionaryWordsRequest : PagedRequest
{
    public const string Route = "/api/dictionary/words";
    public string? Search { get; set; }
    public int? Tag { get; set; }
    public string? WordType { get; set; }
}

public record DictionaryWordItem(int Id, string Word, string WordType, string? Pronunciation, string VietnameseMeaning, int? RootWordId, string? RootWord, IReadOnlyList<TagItem> Tags);

public record TagItem(int Id, string Name);

public class GetDictionaryWords(IListDictionaryWordsQueryService _queryService)
    : Endpoint<GetDictionaryWordsRequest, PagedResponse<DictionaryWordItem>>
{
    public override void Configure()
    {
        Get(GetDictionaryWordsRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<PagedResponse<DictionaryWordItem>> ExecuteAsync(GetDictionaryWordsRequest req, CancellationToken ct)
    {
        var take = Math.Min(req.Take, 100);
        var result = await _queryService.ListAsync(
            new ListDictionaryWordsRequest(req.Search, req.Tag, req.WordType, req.Page, take), ct);

        var items = result.Items.Select(i => new DictionaryWordItem(
            i.Id, i.Word, i.WordType, i.Pronunciation, i.VietnameseMeaning,
            i.RootWordId, i.RootWord,
            i.Tags.Select(t => new TagItem(t.Id, t.Name)).ToList()
        )).ToList();

        return new PagedResponse<DictionaryWordItem>(items, result.TotalCount);
    }
}
