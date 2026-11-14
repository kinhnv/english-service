using EnglishService.Core.ToeicAggregate;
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

        var questions = await (
            from q in _db.ToeicQuestions.AsNoTracking()
            where q.Words.Any(w => w.DictionaryWordId == entity.Id)
            join i in _db.ToeicItems.AsNoTracking() on EF.Property<ToeicItemId>(q, "ToeicItemId") equals i.Id
            orderby i.Id, q.OrderIndex
            select new { i.Part, ItemId = i.Id, QuestionId = q.Id, q.Text }).ToListAsync(ct);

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
                wt.Tag.Name)).ToList(),
            questions.Select(q => new WordToeicQuestionDto(q.Part.Value, q.ItemId.Value, q.QuestionId.Value, q.Text)).ToList()
        );
    }
}
