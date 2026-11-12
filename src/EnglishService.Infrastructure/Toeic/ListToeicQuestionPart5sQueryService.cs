using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicQuestionPart5sQueryService : IListToeicQuestionPart5sQueryService
{
  private readonly AppDbContext _context;

  public ListToeicQuestionPart5sQueryService(AppDbContext context)
  {
    _context = context;
  }

  public async Task<PagedList<ToeicQuestionPart5SummaryDto>> ListAsync(
    string? search,
    int[]? tagIds,
    int page,
    int take,
    CancellationToken ct)
  {
    var query = _context.ToeicQuestionPart5s.AsNoTracking();

    if (!string.IsNullOrWhiteSpace(search))
    {
      query = query.Where(q => q.Text.Contains(search));
    }

    if (tagIds != null && tagIds.Length > 0)
    {
      query = query.Where(q => tagIds.All(tid => q.ToeicQuestionPart5Tags.Any(qt => qt.TagId == TagId.From(tid))));
    }

    var totalCount = await query.CountAsync(ct);

    var items = await query
      .Include(q => q.ToeicQuestionPart5Tags)
      .ThenInclude(qt => qt.Tag)
      .Skip((page - 1) * take)
      .Take(take)
      .Select(q => new ToeicQuestionPart5SummaryDto(
        q.Id.Value,
        q.Text,
        q.ToeicQuestionPart5Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)).ToList(),
        !string.IsNullOrWhiteSpace(q.Explanation),
        0)) // TODO: T-D11 remove Score from DTO
      .ToListAsync(ct);

    return new PagedList<ToeicQuestionPart5SummaryDto>(items, totalCount);
  }
}
