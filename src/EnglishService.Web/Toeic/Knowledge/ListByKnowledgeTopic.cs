using EnglishService.UseCases.Toeic.Knowledge;

namespace EnglishService.Web.Toeic.Knowledge;

public record ListToeicQuestionsByKnowledgeTopicRequest
{
  public int KnowledgeTopicId { get; set; }
}

public class ListByKnowledgeTopic(IMediator mediator)
  : Endpoint<ListToeicQuestionsByKnowledgeTopicRequest, IReadOnlyList<LinkedToeicQuestionDto>>
{
  public override void Configure()
  {
    Get("/api/toeic/knowledge-topics/{KnowledgeTopicId}/questions");
    Tags("Toeic.Knowledge");
    Summary(s => s.Summary = "List TOEIC questions (all parts) linked to a MyAssistant knowledge topic");
  }

  public override async Task<IReadOnlyList<LinkedToeicQuestionDto>> ExecuteAsync(ListToeicQuestionsByKnowledgeTopicRequest req, CancellationToken ct)
    => (await mediator.Send(new ListToeicQuestionsByKnowledgeTopicQuery(req.KnowledgeTopicId), ct)).Value;
}
