using EnglishService.UseCases.Common;

namespace EnglishService.UseCases.Toeic;

public record ToeicPassageSetPart7SummaryDto(int Id, int PassageCount, string? FirstPassageTitle, IEnumerable<QuestionTagRefDto> Tags, int QuestionCount);

public interface IListToeicPassageSetPart7sQueryService
{
    Task<PagedList<ToeicPassageSetPart7SummaryDto>> ListAsync(string? search, int[]? tagIds, int page, int pageSize, CancellationToken ct);
}
