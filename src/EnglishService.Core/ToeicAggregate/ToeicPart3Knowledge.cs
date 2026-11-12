using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart3Knowledge
{
  public ToeicConversationPart3Id ToeicConversationPart3Id { get; private set; }
  public KnowledgeTopicId KnowledgeTopicId { get; private set; }

  public KnowledgeTopic? KnowledgeTopic { get; private set; }

  private ToeicPart3Knowledge() { }

  public ToeicPart3Knowledge(ToeicConversationPart3Id conversationId, KnowledgeTopicId knowledgeTopicId)
  {
    ToeicConversationPart3Id = conversationId;
    KnowledgeTopicId = knowledgeTopicId;
  }
}
