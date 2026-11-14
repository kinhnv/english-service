using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Knowledge;

namespace EnglishService.Web.Toeic.Knowledge;

public record ListKnowledgeTopicsRequest
{
  public string? Search { get; set; }
  public int Take { get; set; } = 20;
}

public class ListTopics(IMediator mediator) : Endpoint<ListKnowledgeTopicsRequest, Ok<IReadOnlyList<KnowledgeTopicRefDto>>>
{
  public override void Configure()
  {
    Get("/api/toeic/knowledge-topics");
    Tags("Toeic.Knowledge");
    Summary(s => s.Summary = "Search knowledge topics (replica) that TOEIC items can link to");
  }

  public override async Task<Ok<IReadOnlyList<KnowledgeTopicRefDto>>> ExecuteAsync(ListKnowledgeTopicsRequest req, CancellationToken ct)
    => TypedResults.Ok((await mediator.Send(new ListKnowledgeTopicsQuery(req.Search, req.Take), ct)).Value);
}
