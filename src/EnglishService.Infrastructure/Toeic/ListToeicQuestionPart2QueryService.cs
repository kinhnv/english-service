using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicQuestionPart2QueryService : IListToeicQuestionPart2QueryService
{
    private readonly AppDbContext _context;

    public ListToeicQuestionPart2QueryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedList<ToeicQuestionPart2SummaryDto>> ListAsync(
        string? search,
        IEnumerable<int> tags,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.ToeicQuestionPart2s.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(q => q.QuestionText.Contains(search));
        }

        var tagList = tags?.ToList();
        if (tagList is { Count: > 0 })
        {
            query = query.Where(q => q.ToeicQuestionPart2Tags.Any(t => tagList.Contains(t.TagId.Value)));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Include(q => q.ToeicQuestionPart2Tags)
            .ThenInclude(qt => qt.Tag)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new ToeicQuestionPart2SummaryDto(
                q.Id.Value,
                q.AudioUrl,
                q.QuestionText,
                q.Explanation,
                q.ToeicQuestionPart2Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)).ToList()
            ))
            .ToListAsync(ct);

        return new PagedList<ToeicQuestionPart2SummaryDto>(items, totalCount);
    }
}
