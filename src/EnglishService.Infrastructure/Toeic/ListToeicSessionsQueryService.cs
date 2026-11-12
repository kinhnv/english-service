using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicSessionsQueryService : IListToeicSessionsQueryService
{
  private readonly AppDbContext _context;

  public ListToeicSessionsQueryService(AppDbContext context)
  {
    _context = context;
  }

  public async Task<PagedList<ToeicSessionSummaryDto>> ListAsync(UserId userId, int page, int take, ToeicPart? part = null, CancellationToken ct = default)
  {
    var query = _context.ToeicSessions.AsNoTracking().Where(s => s.UserId == userId);

    if (part != null)
        query = query.Where(s => s.Part == part);

    var totalCount = await query.CountAsync(ct);

    var items = await query
      .OrderByDescending(s => s.StartedAt)
      .Include(s => s.ToeicSessionTags)
      .ThenInclude(st => st.Tag)
      .Skip((page - 1) * take)
      .Take(take)
      .Select(s => new ToeicSessionSummaryDto(
        s.Id.Value,
        s.StartedAt,
        s.TotalQuestions,
        s.CorrectCount,
        s.Part!.Name.ToLowerInvariant(),
        s.ToeicSessionTags.Select(st => new QuestionTagRefDto(st.Tag!.Id.Value, st.Tag!.Name)).ToList()))
      .ToListAsync(ct);

    return new PagedList<ToeicSessionSummaryDto>(items, totalCount);
  }
}
