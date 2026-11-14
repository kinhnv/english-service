using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.LearningAggregate;
using EnglishService.UseCases.Learning;

namespace EnglishService.Infrastructure.Services;

public class LearningService(AppDbContext _db) : ILearningService
{
  public async Task<LearningContentDto> GetContentAsync(CancellationToken ct)
  {
    // ponytail: the whole dictionary in one response (hundreds of words, ~100 KB); add `?since=` if it grows to thousands.
    var words = await _db.DictionaryWords.AsNoTracking().Include(w => w.Tags).ThenInclude(t => t.Tag)
      .OrderBy(w => w.Word).ToListAsync(ct);
    var dtos = words.Select(w => new LearningWordDto(
      w.Id.Value, w.Word, w.WordType.Name, w.Pronunciation, w.VietnameseMeaning, w.RootWordId?.Value,
      w.Tags.Select(t => t.Tag.Name).Order().ToList())).ToList();
    return new LearningContentDto(dtos);
  }

  public async Task<IReadOnlyList<WordScoreDto>> SyncAsync(int userId, Guid batchId, IReadOnlyList<WordScoreDelta> deltas, CancellationToken ct)
  {
    var sums = deltas.Where(d => d.WordId > 0 && d.Delta != 0)
      .GroupBy(d => d.WordId).ToDictionary(g => g.Key, g => g.Sum(d => d.Delta));
    // Nothing to add (a plain read) or a retry of a batch already applied: just answer the scores.
    if (sums.Count == 0 || await _db.ScoreSyncBatches.AnyAsync(b => b.Id == batchId, ct))
      return await ScoresAsync(userId, ct);

    var now = DateTime.UtcNow.AddHours(7);
    var ids = sums.Keys.Select(DictionaryWordId.From).ToList();
    var existing = await _db.DictionaryWords.Where(w => ids.Contains(w.Id)).Select(w => w.Id).ToListAsync(ct);
    var stored = await _db.WordScores.Where(s => s.UserId == userId && ids.Contains(s.WordId)).ToDictionaryAsync(s => s.WordId, ct);

    foreach (var id in existing)
    {
      if (!stored.TryGetValue(id, out var score))
        _db.WordScores.Add(score = new WordScore(userId, id));
      score.Add(sums[id.Value], now);
    }
    // One SaveChanges: the batch row and the scores commit together, so a retry can't double-count.
    _db.ScoreSyncBatches.Add(new ScoreSyncBatch(batchId, userId, now));
    try
    {
      await _db.SaveChangesAsync(ct);
    }
    catch (DbUpdateException)
    {
      // The same batch raced in on another request and won (its deltas are in); anything else is a real error.
      _db.ChangeTracker.Clear();
      if (!await _db.ScoreSyncBatches.AnyAsync(b => b.Id == batchId, ct)) throw;
    }
    return await ScoresAsync(userId, ct);
  }

  private async Task<IReadOnlyList<WordScoreDto>> ScoresAsync(int userId, CancellationToken ct) =>
    await _db.WordScores.AsNoTracking().Where(s => s.UserId == userId)
      .OrderBy(s => s.WordId).Select(s => new WordScoreDto(s.WordId.Value, s.Score)).ToListAsync(ct);
}
