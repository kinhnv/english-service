using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart2Knowledge
{
  public ToeicQuestionPart2Id ToeicQuestionPart2Id { get; private set; }
  public KnowledgeTopicId KnowledgeTopicId { get; private set; }

  public KnowledgeTopic? KnowledgeTopic { get; private set; }

  public ToeicPart2Knowledge(KnowledgeTopicId knowledgeTopicId)
  {
    KnowledgeTopicId = knowledgeTopicId;
  }
}
