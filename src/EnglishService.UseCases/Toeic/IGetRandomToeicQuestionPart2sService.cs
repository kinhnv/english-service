using EnglishService.Core.UserAggregate;

namespace EnglishService.UseCases.Toeic;

public interface IGetRandomToeicQuestionPart2sService
{
    Task<IEnumerable<ToeicQuestionPart2WithAnswersDto>> GetRandomAsync(UserId userId, int[]? tagIds, int count, CancellationToken ct);
}
