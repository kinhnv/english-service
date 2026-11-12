namespace EnglishService.UseCases.Toeic;

public record QuestionTagRefDto(int Id, string Name);

public record ToeicQuestionPart5SummaryDto(int Id, string Text, IEnumerable<QuestionTagRefDto> Tags, bool HasExplanation, int Score);

public interface IListToeicQuestionPart5sQueryService
{
    Task<PagedList<ToeicQuestionPart5SummaryDto>> ListAsync(string? search, int[]? tagIds, int page, int take, CancellationToken ct);
}
