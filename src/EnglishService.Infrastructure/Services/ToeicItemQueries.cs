using System.Linq.Expressions;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Knowledge;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Services;

/// <summary>Read side of TOEIC items. Every query projects the columns it needs, so the image/audio bytes are read only
/// by <see cref="GetFileAsync"/>.</summary>
public class ToeicItemQueries(AppDbContext db) : IToeicItemQueries
{
  // Projection of a whole item (nested collections are translated by EF; no byte[] column is selected).
  private static readonly Expression<Func<ToeicItem, ToeicItemDto>> Detail = i => new ToeicItemDto(
    i.Id.Value, i.Part.Value, i.Title, i.Text, i.Image != null, i.Audio != null, i.Explanation,
    i.Tags.OrderBy(t => t.TagId).Select(t => new TagRefDto(t.TagId.Value, t.Tag!.Name)).ToList(),
    i.KnowledgeLinks.OrderBy(k => k.KnowledgeTopicId).Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopicId.Value, k.KnowledgeTopic!.Title)).ToList(),
    i.Passages.OrderBy(p => p.OrderIndex).Select(p => new ToeicPassageDto(p.Id.Value, p.OrderIndex, p.Type.Name, p.Title, p.Text)).ToList(),
    i.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionDto(q.Id.Value, q.OrderIndex, q.Text, q.Explanation,
      q.Answers.OrderBy(a => a.OrderIndex).Select(a => new ToeicAnswerDto(a.Id.Value, a.OrderIndex, a.Text, a.IsCorrect)).ToList(),
      q.Words.OrderBy(w => w.DictionaryWordId).Select(w => new WordRefDto(w.DictionaryWordId.Value, w.Word!.Word, w.Word.WordType.Name)).ToList())).ToList());

  public async Task<ToeicItemDto?> GetAsync(ToeicPart part, int id, CancellationToken ct)
  {
    if (id <= 0) return null;
    var itemId = ToeicItemId.From(id);
    return await db.ToeicItems.AsNoTracking().AsSplitQuery().Where(i => i.Id == itemId && i.Part == part).Select(Detail).FirstOrDefaultAsync(ct);
  }

  public async Task<IReadOnlyList<ToeicItemDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
  {
    var itemIds = ids.Select(ToeicItemId.From).ToList();
    return await db.ToeicItems.AsNoTracking().AsSplitQuery().Where(i => itemIds.Contains(i.Id)).OrderBy(i => i.Id).Select(Detail).ToListAsync(ct);
  }

  public async Task<ToeicFile?> GetFileAsync(ToeicPart part, int id, ToeicFileKind kind, CancellationToken ct)
  {
    if (id <= 0) return null;
    var itemId = ToeicItemId.From(id);
    var items = db.ToeicItems.AsNoTracking().Where(i => i.Id == itemId && i.Part == part);
    var row = kind == ToeicFileKind.Image
      ? await items.Select(i => new { Type = i.ImageContentType, Data = i.Image }).FirstOrDefaultAsync(ct)
      : await items.Select(i => new { Type = i.AudioContentType, Data = i.Audio }).FirstOrDefaultAsync(ct);
    return row?.Data is null ? null : new ToeicFile(row.Type ?? "application/octet-stream", row.Data);
  }

  public async Task<PagedList<ToeicItemSummaryDto>> ListAsync(ToeicPart part, string? search, IReadOnlyCollection<int> tagIds, int page, int take, CancellationToken ct)
  {
    var query = db.ToeicItems.AsNoTracking().Where(i => i.Part == part);
    if (!string.IsNullOrWhiteSpace(search))
    {
      var s = search.Trim();
      query = query.Where(i =>
        (i.Title != null && i.Title.Contains(s)) || (i.Text != null && i.Text.Contains(s)) ||
        (i.Explanation != null && i.Explanation.Contains(s)) ||
        i.Questions.Any(q => q.Text != null && q.Text.Contains(s)) ||
        i.Passages.Any(p => p.Text.Contains(s) || (p.Title != null && p.Title.Contains(s))));
    }
    foreach (var tid in tagIds.Distinct())
    {
      if (tid <= 0) return new PagedList<ToeicItemSummaryDto>([], 0);
      var tagId = TagId.From(tid); // one parameter per tag: every tag must be on the item
      query = query.Where(i => i.Tags.Any(t => t.TagId == tagId));
    }

    var total = await query.CountAsync(ct);
    var items = await query.OrderBy(i => i.Id).Skip((page - 1) * take).Take(take).AsSplitQuery().Select(i => new ToeicItemSummaryDto(
      i.Id.Value, i.Title, i.Text, i.Image != null, i.Audio != null, i.Explanation,
      i.Questions.OrderBy(q => q.OrderIndex).Select(q => q.Text).FirstOrDefault(),
      i.Passages.OrderBy(p => p.OrderIndex).Select(p => p.Title).FirstOrDefault(),
      i.Passages.Count, i.Questions.Count,
      i.Tags.OrderBy(t => t.TagId).Select(t => new TagRefDto(t.TagId.Value, t.Tag!.Name)).ToList())).ToListAsync(ct);
    return new PagedList<ToeicItemSummaryDto>(items, total);
  }

  public async Task<HashSet<string>> ExistingKeysAsync(ToeicPart part, IReadOnlyCollection<string> keys, CancellationToken ct)
  {
    if (keys.Count == 0) return [];
    var list = keys.Distinct().ToList();
    return (await db.ToeicItems.AsNoTracking().Where(i => i.Part == part && list.Contains(i.IdempotencyKey))
      .Select(i => i.IdempotencyKey).ToListAsync(ct)).ToHashSet();
  }
}
