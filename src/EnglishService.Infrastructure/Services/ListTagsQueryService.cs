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
        // Part1/2/5 tags link directly to each question (1 row = 1 question), but
        // Part3/4/6/7 tags link to the container (conversation/talk/passage/set), which
        // holds multiple questions — sum the questions inside each tagged container instead
        // of counting tag rows, or multi-question parts undercount.
        _context.Set<ToeicQuestionPart1Tag>().Count(qt => qt.TagId == tag.Id)
          + _context.Set<ToeicQuestionPart2Tag>().Count(qt => qt.TagId == tag.Id)
          + (_context.ToeicConversationPart3s.Where(c => c.ToeicPart3Tags.Any(t => t.TagId == tag.Id)).Sum(c => (int?)c.Questions.Count) ?? 0)
          + (_context.ToeicTalkPart4s.Where(t => t.ToeicPart4Tags.Any(tg => tg.TagId == tag.Id)).Sum(t => (int?)t.Questions.Count) ?? 0)
          + _context.Set<ToeicQuestionPart5Tag>().Count(qt => qt.TagId == tag.Id)
          + (_context.ToeicPassagePart6s.Where(p => p.ToeicPart6Tags.Any(t => t.TagId == tag.Id)).Sum(p => (int?)p.Questions.Count) ?? 0)
          + (_context.ToeicPassageSetPart7s.Where(s => s.ToeicPart7Tags.Any(t => t.TagId == tag.Id)).Sum(s => (int?)s.Questions.Count) ?? 0)))
      .ToListAsync(ct);
  }
}
