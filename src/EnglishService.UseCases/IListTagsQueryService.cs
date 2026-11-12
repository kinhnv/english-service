namespace EnglishService.UseCases;

public record TagSummaryDto(int Id, string Name, int QuestionCount);

public interface IListTagsQueryService
{
    Task<IEnumerable<TagSummaryDto>> ListAsync(CancellationToken ct);
}
