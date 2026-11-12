using EnglishService.UseCases.Common;

namespace EnglishService.UseCases.Toeic;

public record ToeicTalkPart4SummaryDto(int Id, string? AudioUrl, string TalkTextPreview, IEnumerable<QuestionTagRefDto> Tags, int QuestionCount);

public interface IListToeicTalkPart4sQueryService
{
    Task<PagedList<ToeicTalkPart4SummaryDto>> ListAsync(string? search, int[]? tagIds, int page, int pageSize, CancellationToken ct);
}
