using EnglishService.UseCases.Toeic.Part3;

namespace EnglishService.UseCases.Toeic;

public interface IGetRandomToeicConversationPart3sService
{
    Task<List<ToeicConversationPart3DetailDto>> GetRandomAsync(int[]? tagIds, int count, int userId, CancellationToken ct);
}
