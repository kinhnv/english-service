using EnglishService.Core.UserAggregate;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.UseCases.Toeic;

public interface IGetRandomToeicQuestionPart5sService
{
    Task<IEnumerable<ToeicQuestionPart5WithAnswersDto>> GetRandomAsync(UserId userId, int[] tagIds, int count, CancellationToken ct);
}
