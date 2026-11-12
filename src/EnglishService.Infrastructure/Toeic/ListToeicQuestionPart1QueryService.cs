using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicQuestionPart1QueryService : IListToeicQuestionPart1QueryService
{
    private readonly AppDbContext _context;

    public ListToeicQuestionPart1QueryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedList<ToeicQuestionPart1SummaryDto>> ListAsync(
        string? search,
        int[]? tagIds,
        int page,
        int take,
        CancellationToken ct)
    {
        var query = _context.ToeicQuestionPart1s.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(q => q.ImageUrl.Contains(search) || (q.Explanation != null && q.Explanation.Contains(search)));
        }

        if (tagIds != null && tagIds.Length > 0)
        {
            query = query.Where(q => q.ToeicQuestionPart1Tags.Any(t => tagIds.Contains(t.TagId.Value)));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Include(q => q.ToeicQuestionPart1Tags)
            .ThenInclude(qt => qt.Tag)
            .Skip((page - 1) * take)
            .Take(take)
            .Select(q => new ToeicQuestionPart1SummaryDto(
                q.Id.Value,
                q.ImageUrl,
                q.AudioUrl,
                q.Explanation,
                q.ToeicQuestionPart1Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)).ToList()
            ))
            .ToListAsync(ct);

        return new PagedList<ToeicQuestionPart1SummaryDto>(items, totalCount);
    }
}
