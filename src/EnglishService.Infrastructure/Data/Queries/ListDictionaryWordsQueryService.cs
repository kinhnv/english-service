using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.Infrastructure.Data.Queries;

public class ListDictionaryWordsQueryService(AppDbContext _db) : IListDictionaryWordsQueryService
{
    public async Task<PagedList<DictionaryWordListItemDto>> ListAsync(ListDictionaryWordsRequest request, CancellationToken ct)
    {
        var query = _db.DictionaryWords.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(w => w.Word.Contains(request.Search)
                || w.VietnameseMeaning.Contains(request.Search));

        if (request.TagId.HasValue)
        {
            var tagId = TagId.From(request.TagId.Value);
            query = query.Where(w => w.Tags.Any(t => t.TagId == tagId));
        }

        if (!string.IsNullOrWhiteSpace(request.WordType))
            query = query.Where(w => w.WordType == WordType.FromName(request.WordType, false));

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(w => w.Word)
            .Skip((request.Page - 1) * request.Take)
            .Take(request.Take)
            .Select(w => new DictionaryWordListItemDto(
                w.Id.Value,
                w.Word,
                w.WordType.Name,
                w.Pronunciation,
                w.VietnameseMeaning,
                w.RootWordId != null ? w.RootWordId.Value.Value : (int?)null,
                w.RootWord != null ? w.RootWord.Word : null,
                w.Tags.Select(t => new DictionaryWordTagDto(
                    t.Tag.Id.Value,
                    t.Tag.Name
                )).ToList()
            ))
            .ToListAsync(ct);

        return new PagedList<DictionaryWordListItemDto>(items, totalCount);
    }
}
