using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.Infrastructure.Data.Queries;

public class GetDictionaryQuizCandidateWordsQueryService(AppDbContext _db)
    : IGetDictionaryQuizCandidateWordsQueryService
{
    public async Task<IReadOnlyList<FlashcardWordDto>> GetCandidatesAsync(
        UserId userId, int? tagId, string? wordType, CancellationToken ct)
    {
        var query = _db.DictionaryWords.AsNoTracking();

        if (tagId.HasValue)
        {
            var id = TagId.From(tagId.Value);
            query = query.Where(w => w.Tags.Any(t => t.TagId == id));
        }

        if (!string.IsNullOrEmpty(wordType))
            query = query.Where(w => w.WordType == WordType.FromName(wordType, false));

        return await query
            .Select(w => new FlashcardWordDto(
                w.Id.Value,
                w.Word,
                w.WordType.Name,
                w.Pronunciation,
                w.VietnameseMeaning,
                _db.UserDictionaryWordScores
                    .Where(s => s.UserId == userId && s.DictionaryWordId == w.Id)
                    .Select(s => s.Score)
                    .FirstOrDefault()))
            .ToListAsync(ct);
    }
}
