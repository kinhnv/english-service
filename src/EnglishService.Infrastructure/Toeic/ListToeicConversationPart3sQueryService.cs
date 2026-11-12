using Microsoft.EntityFrameworkCore;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicConversationPart3sQueryService : IListToeicConversationPart3sQueryService
{
    private readonly AppDbContext _db;

    public ListToeicConversationPart3sQueryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedList<ToeicConversationPart3SummaryDto>> ListAsync(
        string? search,
        int[]? tagIds,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _db.ToeicConversationPart3s.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.ConversationText.Contains(search));
        }

        if (tagIds != null && tagIds.Length > 0)
        {
            query = query.Where(c => tagIds.All(tid => c.ToeicPart3Tags.Any(ct => ct.TagId == TagId.From(tid))));
        }

        var totalCount = await query.CountAsync(ct);

        var raw = await query
            .Include(c => c.ToeicPart3Tags)
            .ThenInclude(t => t.Tag)
            .Include(c => c.Questions)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = raw.Select(c => new ToeicConversationPart3SummaryDto(
                c.Id.Value,
                c.AudioUrl,
                c.ConversationText.Length > 100 ? c.ConversationText[..100] + "..." : c.ConversationText,
                c.ToeicPart3Tags.Select(t => t.Tag!.Name).ToList(),
                c.Questions.Count))
            .ToList();

        return new PagedList<ToeicConversationPart3SummaryDto>(items, totalCount);
    }
}
