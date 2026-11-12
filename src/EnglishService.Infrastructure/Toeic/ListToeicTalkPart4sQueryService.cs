using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicTalkPart4sQueryService : IListToeicTalkPart4sQueryService
{
    private readonly AppDbContext _db;

    public ListToeicTalkPart4sQueryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedList<ToeicTalkPart4SummaryDto>> ListAsync(
        string? search,
        int[]? tagIds,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _db.ToeicTalkPart4s.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.TalkText.Contains(search));
        }

        if (tagIds != null && tagIds.Length > 0)
        {
            query = query.Where(p => tagIds.All(tid => p.ToeicPart4Tags.Any(pt => pt.TagId == TagId.From(tid))));
        }

        var totalCount = await query.CountAsync(ct);

        var raw = await query
            .Include(p => p.ToeicPart4Tags)
            .ThenInclude(t => t.Tag)
            .Include(p => p.Questions)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = raw.Select(p => new ToeicTalkPart4SummaryDto(
                p.Id.Value,
                p.AudioUrl,
                p.TalkText.Length > 100 ? p.TalkText[..100] + "..." : p.TalkText,
                p.ToeicPart4Tags.Select(pt => new QuestionTagRefDto(pt.Tag!.Id.Value, pt.Tag!.Name)).ToList(),
                p.Questions.Count))
            .ToList();

        return new PagedList<ToeicTalkPart4SummaryDto>(items, totalCount);
    }
}
