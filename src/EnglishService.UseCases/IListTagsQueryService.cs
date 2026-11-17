namespace EnglishService.UseCases;

public record TagSummaryDto(int Id, string Name, int QuestionCount, int WordCount);

public interface IListTagsQueryService
{
    Task<IEnumerable<TagSummaryDto>> ListAsync(CancellationToken ct);
}
