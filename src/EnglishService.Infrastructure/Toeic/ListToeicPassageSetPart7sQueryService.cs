using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicPassageSetPart7sQueryService : IListToeicPassageSetPart7sQueryService
{
    private readonly AppDbContext _db;

    public ListToeicPassageSetPart7sQueryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedList<ToeicPassageSetPart7SummaryDto>> ListAsync(
        string? search,
        int[]? tagIds,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _db.ToeicPassageSetPart7s.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s =>
                s.Passages.Any(p => p.PassageTitle!.Contains(search) || p.PassageText.Contains(search)) ||
                s.Questions.Any(q => q.QuestionText.Contains(search)));
        }

        if (tagIds != null && tagIds.Length > 0)
        {
            query = query.Where(s => tagIds.All(tid => s.ToeicPart7Tags.Any(pt => pt.TagId == TagId.From(tid))));
        }

        var totalCount = await query.CountAsync(ct);

        var raw = await query
            .Include(s => s.ToeicPart7Tags)
            .ThenInclude(pt => pt.Tag)
            .Include(s => s.Questions)
            .Include(s => s.Passages)
            .OrderBy(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = raw.Select(s => new ToeicPassageSetPart7SummaryDto(
                s.Id.Value,
                s.PassageCount,
                s.Passages.OrderBy(p => p.OrderIndex).FirstOrDefault()?.PassageTitle,
                s.ToeicPart7Tags.Select(pt => new QuestionTagRefDto(pt.Tag!.Id.Value, pt.Tag!.Name)).ToList(),
                s.Questions.Count))
            .ToList();

        return new PagedList<ToeicPassageSetPart7SummaryDto>(items, totalCount);
    }
}
