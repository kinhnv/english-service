using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.Infrastructure.Data.Queries;

public class GetDictionaryWordByIdQueryService(AppDbContext _db) : IGetDictionaryWordByIdQueryService
{
    public async Task<DictionaryWordDetailDto?> GetByIdAsync(DictionaryWordId id, CancellationToken ct = default)
    {
        var entity = await _db.DictionaryWords
            .AsNoTracking()
            .Include(w => w.RootWord)
            .Include(w => w.DerivedWords)
            .Include(w => w.Tags)
            .ThenInclude(wt => wt.Tag)
            .Where(w => w.Id == DictionaryWordId.From(id.Value))
            .FirstOrDefaultAsync(ct);

        if (entity == null) return null;

        return new DictionaryWordDetailDto(
            entity.Id.Value,
            entity.Word,
            entity.WordType.Name,
            entity.Pronunciation,
            entity.VietnameseMeaning,
            entity.RootWordId?.Value,
            entity.RootWord != null
                ? new DictionaryWordSummaryDto(entity.RootWord.Id.Value, entity.RootWord.Word, entity.RootWord.WordType.Name)
                : null,
            entity.DerivedWords.Select(dw => new DictionaryWordSummaryDto(dw.Id.Value, dw.Word, dw.WordType.Name)).ToList(),
            entity.Tags.Select(wt => new DictionaryWordTagDto(
                wt.Tag.Id.Value,
                wt.Tag.Name)).ToList()
        );
    }
}
