namespace EnglishService.UseCases.Knowledge;

public record KnowledgeTopicRefDto(int Id, string Title);

public interface IListKnowledgeTopicsQueryService
{
  Task<IReadOnlyList<KnowledgeTopicRefDto>> ListAsync(string? search, int take, CancellationToken ct);
}

/// <summary>Knowledge topics (local replica) to link TOEIC items to — replaces MyAssistant's topic search in the admin forms.</summary>
public record ListKnowledgeTopicsQuery(string? Search, int Take) : IQuery<Result<IReadOnlyList<KnowledgeTopicRefDto>>>;

public class ListKnowledgeTopicsHandler(IListKnowledgeTopicsQueryService queryService)
  : IQueryHandler<ListKnowledgeTopicsQuery, Result<IReadOnlyList<KnowledgeTopicRefDto>>>
{
  public async ValueTask<Result<IReadOnlyList<KnowledgeTopicRefDto>>> Handle(ListKnowledgeTopicsQuery query, CancellationToken ct)
    => Result.Success(await queryService.ListAsync(query.Search, Math.Clamp(query.Take, 1, 100), ct));
}
