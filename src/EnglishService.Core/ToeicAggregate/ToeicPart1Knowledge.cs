using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart1Knowledge
{
  public ToeicQuestionPart1Id ToeicQuestionPart1Id { get; private set; }
  public KnowledgeTopicId KnowledgeTopicId { get; private set; }

  public KnowledgeTopic? KnowledgeTopic { get; private set; }

  public ToeicPart1Knowledge(KnowledgeTopicId knowledgeTopicId)
  {
    KnowledgeTopicId = knowledgeTopicId;
  }
}
