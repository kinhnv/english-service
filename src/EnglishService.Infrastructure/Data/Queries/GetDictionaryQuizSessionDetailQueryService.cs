using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.Infrastructure.Data.Queries;

public class GetDictionaryQuizSessionDetailQueryService : IGetDictionaryQuizSessionDetailQueryService
{
    private readonly AppDbContext _dbContext;

    public GetDictionaryQuizSessionDetailQueryService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DictionaryQuizSessionDetailDto?> GetAsync(int sessionId, UserId userId, CancellationToken ct)
    {
        var id = DictionaryQuizSessionId.From(sessionId);

        var session = await (
            from s in _dbContext.DictionaryQuizSessions.AsNoTracking()
            where s.Id == id && s.UserId == userId
            select new DictionaryQuizSessionDetailDto(
                s.Id.Value,
                s.StartedAt,
                s.TotalQuestions,
                s.CorrectCount,
                (from a in s.Answers
                 join w in _dbContext.DictionaryWords on a.DictionaryWordId equals w.Id
                 select new DictionaryQuizSessionAnswerDto(
                     a.DictionaryWordId.Value,
                     w.Word,
                     w.WordType.Name,
                     w.VietnameseMeaning,
                     0, // TODO: T-D11 remove Score from DTO
                     a.IsCorrect,
                     a.Mode.Name
                 )).ToList()
            ))
            .FirstOrDefaultAsync(ct);

        return session;
    }
}
