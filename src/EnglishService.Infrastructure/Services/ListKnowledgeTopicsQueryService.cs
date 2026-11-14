using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Knowledge;

namespace EnglishService.Infrastructure.Services;

public class ListKnowledgeTopicsQueryService(AppDbContext db) : IListKnowledgeTopicsQueryService
{
  public async Task<IReadOnlyList<KnowledgeTopicRefDto>> ListAsync(string? search, int take, CancellationToken ct)
  {
    var q = db.KnowledgeTopics.AsNoTracking();
    if (!string.IsNullOrWhiteSpace(search)) q = q.Where(t => t.Title.Contains(search.Trim()));
    return await q.OrderBy(t => t.Title).Take(take).Select(t => new KnowledgeTopicRefDto(t.Id.Value, t.Title)).ToListAsync(ct);
  }
}
