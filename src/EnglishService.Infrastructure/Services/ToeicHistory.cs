using System.Linq.Expressions;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Common;

namespace EnglishService.Infrastructure.Services;

public class ToeicHistory(AppDbContext db) : IToeicHistory
{
  public Task<bool> AnyAnswerAsync<TAnswer>(Expression<Func<TAnswer, bool>> predicate, CancellationToken ct) where TAnswer : class
    => db.Set<TAnswer>().AnyAsync(predicate, ct);
}
