using EnglishService.UseCases.Common;

namespace EnglishService.UseCases.Toeic;

public record ToeicPassagePart6SummaryDto(int Id, string? PassageTitle, string? PassageTextPreview, IEnumerable<QuestionTagRefDto> Tags, int QuestionCount);

public interface IListToeicPassagePart6sQueryService
{
    Task<PagedList<ToeicPassagePart6SummaryDto>> ListAsync(string? search, int[]? tagIds, int page, int pageSize, CancellationToken ct);
}
