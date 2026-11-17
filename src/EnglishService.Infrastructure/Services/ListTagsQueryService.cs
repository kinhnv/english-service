using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases;

namespace EnglishService.Infrastructure.Services;

public class ListTagsQueryService : IListTagsQueryService
{
  private readonly AppDbContext _context;

  public ListTagsQueryService(AppDbContext context)
  {
    _context = context;
  }

  public async Task<IEnumerable<TagSummaryDto>> ListAsync(CancellationToken ct)
  {
    return await _context.Tags
      .AsNoTracking()
      .OrderBy(tag => tag.Name)
      .Select(tag => new TagSummaryDto(
        tag.Id.Value,
        tag.Name,
        // Questions of the TOEIC items carrying the tag (one item can hold several questions).
        _context.ToeicItems.Where(i => i.Tags.Any(t => t.TagId == tag.Id)).Sum(i => (int?)i.Questions.Count) ?? 0,
        // Dictionary words carrying the tag.
        _context.DictionaryWords.Count(w => w.Tags.Any(t => t.TagId == tag.Id))))
      .ToListAsync(ct);
  }
}
