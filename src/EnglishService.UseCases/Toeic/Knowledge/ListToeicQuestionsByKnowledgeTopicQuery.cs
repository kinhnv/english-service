namespace EnglishService.UseCases.Toeic.Knowledge;

public record LinkedToeicQuestionDto(string Part, int Id, string DisplayText);

public interface IListToeicQuestionsByKnowledgeTopicQueryService
{
  Task<IReadOnlyList<LinkedToeicQuestionDto>> ListAsync(int knowledgeTopicId, CancellationToken ct);
}

/// <summary>TOEIC questions of every part linked to a MyAssistant knowledge topic (shown on its detail page).</summary>
public record ListToeicQuestionsByKnowledgeTopicQuery(int KnowledgeTopicId) : IQuery<Result<IReadOnlyList<LinkedToeicQuestionDto>>>;

public class ListToeicQuestionsByKnowledgeTopicHandler(IListToeicQuestionsByKnowledgeTopicQueryService _query)
  : IQueryHandler<ListToeicQuestionsByKnowledgeTopicQuery, Result<IReadOnlyList<LinkedToeicQuestionDto>>>
{
  public async ValueTask<Result<IReadOnlyList<LinkedToeicQuestionDto>>> Handle(ListToeicQuestionsByKnowledgeTopicQuery query, CancellationToken ct)
    => Result.Success(await _query.ListAsync(query.KnowledgeTopicId, ct));
}
