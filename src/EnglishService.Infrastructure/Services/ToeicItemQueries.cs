using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Knowledge;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Services;

public class ToeicItemQueries(AppDbContext db) : IToeicItemQueries
{
  private IQueryable<ToeicItem> Full() => db.ToeicItems.AsNoTracking().AsSplitQuery()
    .Include(i => i.Passages)
    .Include(i => i.Questions).ThenInclude(q => q.Answers)
    .Include(i => i.Tags).ThenInclude(t => t.Tag)
    .Include(i => i.KnowledgeLinks).ThenInclude(k => k.KnowledgeTopic);

  public async Task<ToeicItemDto?> GetAsync(ToeicPart part, int id, CancellationToken ct)
  {
    if (id <= 0) return null;
    var itemId = ToeicItemId.From(id);
    var item = await Full().FirstOrDefaultAsync(i => i.Id == itemId && i.Part == part, ct);
    return item is null ? null : Map(item);
  }

  public async Task<IReadOnlyList<ToeicItemDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
  {
    var itemIds = ids.Select(ToeicItemId.From).ToList();
    var items = await Full().Where(i => itemIds.Contains(i.Id)).ToListAsync(ct);
    return items.OrderBy(i => i.Id.Value).Select(Map).ToList();
  }

  public async Task<PagedList<ToeicItemSummaryDto>> ListAsync(ToeicPart part, string? search, IReadOnlyCollection<int> tagIds, int page, int take, CancellationToken ct)
  {
    var query = db.ToeicItems.AsNoTracking().Where(i => i.Part == part);
    if (!string.IsNullOrWhiteSpace(search))
    {
      var s = search.Trim();
      query = query.Where(i =>
        (i.Title != null && i.Title.Contains(s)) || (i.Text != null && i.Text.Contains(s)) ||
        (i.ImageUrl != null && i.ImageUrl.Contains(s)) || (i.Explanation != null && i.Explanation.Contains(s)) ||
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
    var page_ = await query.OrderBy(i => i.Id).Skip((page - 1) * take).Take(take).AsSplitQuery()
      .Include(i => i.Passages)
      .Include(i => i.Questions)
      .Include(i => i.Tags).ThenInclude(t => t.Tag)
      .ToListAsync(ct);
    return new PagedList<ToeicItemSummaryDto>(page_.Select(i => new ToeicItemSummaryDto(
      i.Id.Value, i.Title, i.Text, i.ImageUrl, i.AudioUrl, i.Explanation,
      i.Questions.OrderBy(q => q.OrderIndex).FirstOrDefault()?.Text,
      i.Passages.OrderBy(p => p.OrderIndex).FirstOrDefault()?.Title,
      i.Passages.Count, i.Questions.Count, Tags(i))).ToList(), total);
  }

  public async Task<HashSet<string>> ExistingKeysAsync(ToeicPart part, IReadOnlyCollection<string> keys, CancellationToken ct)
  {
    if (keys.Count == 0) return [];
    var list = keys.Distinct().ToList();
    return (await db.ToeicItems.AsNoTracking().Where(i => i.Part == part && list.Contains(i.IdempotencyKey))
      .Select(i => i.IdempotencyKey).ToListAsync(ct)).ToHashSet();
  }

  private static IReadOnlyList<TagRefDto> Tags(ToeicItem i) =>
    i.Tags.Where(t => t.Tag is not null).OrderBy(t => t.TagId.Value).Select(t => new TagRefDto(t.TagId.Value, t.Tag!.Name)).ToList();

  private static ToeicItemDto Map(ToeicItem i) => new(
    i.Id.Value, i.Part.Value, i.Title, i.Text, i.ImageUrl, i.AudioUrl, i.Explanation,
    Tags(i),
    i.KnowledgeLinks.Where(k => k.KnowledgeTopic is not null).OrderBy(k => k.KnowledgeTopicId.Value)
      .Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopicId.Value, k.KnowledgeTopic!.Title)).ToList(),
    i.Passages.OrderBy(p => p.OrderIndex).Select(p => new ToeicPassageDto(p.Id.Value, p.OrderIndex, p.Type.Name, p.Title, p.Text)).ToList(),
    i.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionDto(q.Id.Value, q.OrderIndex, q.Text, q.Explanation,
      q.Answers.OrderBy(a => a.OrderIndex).Select(a => new ToeicAnswerDto(a.Id.Value, a.OrderIndex, a.Text, a.IsCorrect)).ToList())).ToList());
}
