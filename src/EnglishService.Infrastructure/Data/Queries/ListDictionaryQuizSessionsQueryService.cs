using Microsoft.EntityFrameworkCore;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.Infrastructure.Data.Queries;

public class ListDictionaryQuizSessionsQueryService : IListDictionaryQuizSessionsQueryService
{
    private readonly AppDbContext _dbContext;

    public ListDictionaryQuizSessionsQueryService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyList<DictionaryQuizSessionDto> Items, int TotalCount)> ListAsync(
        UserId userId, int page, int pageSize, CancellationToken ct)
    {
        var query = _dbContext.DictionaryQuizSessions.AsNoTracking().Where(s => s.UserId == userId);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(s => s.StartedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new DictionaryQuizSessionDto(
                s.Id.Value,
                s.StartedAt,
                s.TotalQuestions,
                s.CorrectCount))
            .ToListAsync(ct);

        return (items, totalCount);
    }
}
