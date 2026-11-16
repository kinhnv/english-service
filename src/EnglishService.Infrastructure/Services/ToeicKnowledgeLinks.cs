using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Services;

public class ToeicKnowledgeLinks(AppDbContext db) : IToeicKnowledgeLinks
{
  public async Task<(int Updated, string? Error)> SetAsync(ToeicPart part, IReadOnlyList<ToeicKnowledgeLink> links, CancellationToken ct)
  {
    var itemIds = links.Select(l => ToeicItemId.From(l.ItemId)).Distinct().ToList();
    var questions = await db.ToeicItems.AsNoTracking()
      .Where(i => itemIds.Contains(i.Id) && i.Part == part)
      .SelectMany(i => i.Questions.Select(q => new { ItemId = i.Id, q.OrderIndex, q.Id }))
      .ToListAsync(ct);
    var byPosition = questions.ToDictionary(q => (q.ItemId.Value, q.OrderIndex), q => q.Id);

    var resolved = new List<(ToeicQuestionId Question, IReadOnlyList<int> Knowledges)>();
    foreach (var l in links)
    {
      if (!byPosition.TryGetValue((l.ItemId, l.OrderIndex), out var questionId))
        return (0, questions.Any(q => q.ItemId.Value == l.ItemId)
          ? $"Item {l.ItemId} has no question at position {l.OrderIndex}"
          : $"Part {part.Value} item not found: {l.ItemId}");
      resolved.Add((questionId, l.KnowledgeIds.Where(k => k > 0).Distinct().ToList()));
    }

    var ids = resolved.Select(r => r.Question).ToList();
    db.ToeicQuestionKnowledges.RemoveRange(await db.ToeicQuestionKnowledges.Where(k => ids.Contains(k.QuestionId)).ToListAsync(ct));
    db.ToeicQuestionKnowledges.AddRange(resolved.SelectMany(r => r.Knowledges.Select(k => new ToeicQuestionKnowledge(r.Question, k))));
    await db.SaveChangesAsync(ct);
    return (resolved.Count, null);
  }
}
