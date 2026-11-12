using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.UseCases.Toeic;

public record ToeicSessionSummaryDto(int Id, DateTime StartedAt, int TotalQuestions, int CorrectCount, string Part, IEnumerable<QuestionTagRefDto> Tags);

public interface IListToeicSessionsQueryService
{
    Task<PagedList<ToeicSessionSummaryDto>> ListAsync(UserId userId, int page, int take, ToeicPart? part = null, CancellationToken ct = default);
}
