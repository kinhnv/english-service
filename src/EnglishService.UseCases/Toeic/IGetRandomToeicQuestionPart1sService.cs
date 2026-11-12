using EnglishService.Core.UserAggregate;

namespace EnglishService.UseCases.Toeic;

public interface IGetRandomToeicQuestionPart1sService
{
    Task<List<ToeicQuestionPart1WithAnswersDto>> GetRandomAsync(UserId userId, int[]? tagIds, int count, CancellationToken ct);
}
