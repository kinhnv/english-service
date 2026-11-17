using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.LearningAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Learning;

namespace EnglishService.Infrastructure.Services;

public class LearningService(AppDbContext _db) : ILearningService
{
  public async Task<LearningContentDto> GetContentAsync(CancellationToken ct)
  {
    // ponytail: the whole dictionary and every TOEIC item (text only) in one response (~100s of KB); add `?since=` if it grows.
    var words = await _db.DictionaryWords.AsNoTracking().Include(w => w.Tags).ThenInclude(t => t.Tag)
      .OrderBy(w => w.Word).ToListAsync(ct);
    var dtos = words.Select(w => new LearningWordDto(
      w.Id.Value, w.Word, w.WordType.Name, w.Pronunciation, w.VietnameseMeaning, w.RootWordId?.Value,
      w.Tags.Select(t => t.Tag.Name).Order().ToList())).ToList();

    var knowledge = (await _db.ToeicQuestionKnowledges.AsNoTracking().ToListAsync(ct))
      .GroupBy(k => k.QuestionId).ToDictionary(g => g.Key, g => (IReadOnlyList<int>)g.Select(k => k.KnowledgeId).Order().ToList());
    // Every part. Projected so the image/audio bytes stored on the item are not loaded: the PWA fetches them by URL.
    var toeic = (await _db.ToeicItems.AsNoTracking().AsSplitQuery()
      .OrderBy(i => i.Id)
      .Select(i => new
      {
        i.Id, i.Part, i.Title, i.Text, i.Explanation,
        HasImage = i.Image != null, HasAudio = i.Audio != null,
        Passages = i.Passages.OrderBy(p => p.OrderIndex).Select(p => new { p.Type, p.Title, p.Text }).ToList(),
        Questions = i.Questions.OrderBy(q => q.OrderIndex).Select(q => new
        {
          q.Id, q.Text, q.Explanation,
          Answers = q.Answers.OrderBy(a => a.OrderIndex).Select(a => new LearningToeicAnswerDto(a.Text, a.IsCorrect)).ToList(),
          WordIds = q.Words.Select(w => w.DictionaryWordId).ToList(),
        }).ToList(),
      })
      .ToListAsync(ct))
      .Select(i => new LearningToeicItemDto(i.Id.Value, i.Part.Value, i.Title, i.Text, i.Explanation,
        i.Passages.Select(p => new LearningToeicPassageDto(p.Type.Name, p.Title, p.Text)).ToList(),
        i.Questions.Select(q => new LearningToeicQuestionDto(q.Id.Value, q.Text, q.Explanation, q.Answers,
          knowledge.TryGetValue(q.Id, out var k) ? k : [], q.WordIds.Select(w => w.Value).Order().ToList())).ToList(),
        i.HasImage, i.HasAudio))
      .ToList();
    return new LearningContentDto(dtos, toeic);
  }

  public async Task<LearningScoresDto> SyncAsync(int userId, Guid batchId, IReadOnlyList<WordScoreDelta> words,
    IReadOnlyList<ToeicScoreDelta> toeic, IReadOnlyList<ToeicHardMark> hard, CancellationToken ct)
  {
    var wordSums = Sums(words.Select(d => (d.WordId, d.Delta)));
    var toeicSums = Sums(toeic.Select(d => (d.QuestionId, d.Delta)));
    // Nothing to add (a plain read) or a retry of a batch already applied: just answer the scores.
    if ((wordSums.Count == 0 && toeicSums.Count == 0 && hard.Count == 0) || await _db.ScoreSyncBatches.AnyAsync(b => b.Id == batchId, ct))
      return await ScoresAsync(userId, ct);

    var now = DateTime.UtcNow.AddHours(7);

    var wordIds = wordSums.Keys.Select(DictionaryWordId.From).ToList();
    var existingWords = await _db.DictionaryWords.Where(w => wordIds.Contains(w.Id)).Select(w => w.Id).ToListAsync(ct);
    var storedWords = await _db.WordScores.Where(s => s.UserId == userId && wordIds.Contains(s.WordId)).ToDictionaryAsync(s => s.WordId, ct);
    foreach (var id in existingWords)
    {
      if (!storedWords.TryGetValue(id, out var score))
        _db.WordScores.Add(score = new WordScore(userId, id));
      score.Add(wordSums[id.Value], now);
    }

    var questionIds = toeicSums.Keys.Select(ToeicQuestionId.From).ToList();
    var existingQuestions = await _db.ToeicQuestions.Where(q => questionIds.Contains(q.Id)).Select(q => q.Id).ToListAsync(ct);
    var storedQuestions = await _db.ToeicQuestionScores.Where(s => s.UserId == userId && questionIds.Contains(s.QuestionId)).ToDictionaryAsync(s => s.QuestionId, ct);
    foreach (var id in existingQuestions)
    {
      if (!storedQuestions.TryGetValue(id, out var score))
        _db.ToeicQuestionScores.Add(score = new ToeicQuestionScore(userId, id));
      score.Add(toeicSums[id.Value], now);
    }

    // Marks in order (a later op on the same line wins), against the user's stored lines of those items.
    var itemIds = hard.Select(h => h.ItemId).Where(id => id > 0).Distinct().Select(ToeicItemId.From).ToList();
    var existingItems = (await _db.ToeicItems.Where(i => itemIds.Contains(i.Id)).Select(i => i.Id).ToListAsync(ct)).ToHashSet();
    var storedLines = await _db.ToeicHardLines.Where(l => l.UserId == userId && itemIds.Contains(l.ItemId)).ToListAsync(ct);
    foreach (var mark in hard.Where(h => h.ItemId > 0 && existingItems.Contains(ToeicItemId.From(h.ItemId))))
    {
      var itemId = ToeicItemId.From(mark.ItemId);
      var stored = storedLines.FirstOrDefault(l => l.ItemId == itemId && l.Line == mark.Line);
      if (mark.Marked && stored is null)
      {
        var line = new ToeicHardLine(userId, itemId, mark.Line);
        storedLines.Add(line);
        _db.ToeicHardLines.Add(line);
      }
      else if (!mark.Marked && stored is not null)
      {
        storedLines.Remove(stored);
        _db.ToeicHardLines.Remove(stored);
      }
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

  private static Dictionary<int, int> Sums(IEnumerable<(int Id, int Delta)> deltas) =>
    deltas.Where(d => d.Id > 0 && d.Delta != 0).GroupBy(d => d.Id).ToDictionary(g => g.Key, g => g.Sum(d => d.Delta));

  private async Task<LearningScoresDto> ScoresAsync(int userId, CancellationToken ct) => new(
    await _db.WordScores.AsNoTracking().Where(s => s.UserId == userId)
      .OrderBy(s => s.WordId).Select(s => new WordScoreDto(s.WordId.Value, s.Score, s.UpdatedAt)).ToListAsync(ct),
    await _db.ToeicQuestionScores.AsNoTracking().Where(s => s.UserId == userId)
      .OrderBy(s => s.QuestionId).Select(s => new ToeicScoreDto(s.QuestionId.Value, s.Score)).ToListAsync(ct),
    await _db.ToeicHardLines.AsNoTracking().Where(l => l.UserId == userId)
      .OrderBy(l => l.ItemId).ThenBy(l => l.Id).Select(l => new ToeicHardLineDto(l.ItemId.Value, l.Line)).ToListAsync(ct));
}
