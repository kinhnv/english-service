using EnglishService.UseCases.Common;

namespace EnglishService.UseCases.Toeic;

public record ToeicConversationPart3SummaryDto(int Id, string? AudioUrl, string ConversationTextPreview, IEnumerable<string> Tags, int QuestionCount);

public interface IListToeicConversationPart3sQueryService
{
    Task<PagedList<ToeicConversationPart3SummaryDto>> ListAsync(string? search, int[]? tagIds, int page, int pageSize, CancellationToken ct);
}
