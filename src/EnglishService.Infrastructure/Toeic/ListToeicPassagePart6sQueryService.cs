using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicPassagePart6sQueryService : IListToeicPassagePart6sQueryService
{
    private readonly AppDbContext _db;

    public ListToeicPassagePart6sQueryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedList<ToeicPassagePart6SummaryDto>> ListAsync(
        string? search,
        int[]? tagIds,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _db.ToeicPassagePart6s.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.PassageTitle!.Contains(search) || p.PassageText.Contains(search));
        }

        if (tagIds != null && tagIds.Length > 0)
        {
            query = query.Where(p => tagIds.All(tid => p.ToeicPart6Tags.Any(pt => pt.TagId == TagId.From(tid))));
        }

        var totalCount = await query.CountAsync(ct);

        var raw = await query
            .Include(p => p.ToeicPart6Tags)
            .ThenInclude(t => t.Tag)
            .Include(p => p.Questions)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = raw.Select(p => new ToeicPassagePart6SummaryDto(
                p.Id.Value,
                p.PassageTitle,
                p.PassageText.Length > 100 ? p.PassageText[..100] + "..." : p.PassageText,
                p.ToeicPart6Tags.Select(pt => new QuestionTagRefDto(pt.Tag!.Id.Value, pt.Tag!.Name)).ToList(),
                p.Questions.Count))
            .ToList();

        return new PagedList<ToeicPassagePart6SummaryDto>(items, totalCount);
    }
}
