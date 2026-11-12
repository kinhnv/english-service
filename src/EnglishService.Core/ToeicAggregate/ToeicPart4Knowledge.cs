using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart4Knowledge
{
    public ToeicTalkPart4Id ToeicTalkPart4Id { get; private set; }
    public KnowledgeTopicId KnowledgeTopicId { get; private set; }
    public KnowledgeTopic? KnowledgeTopic { get; private set; }

    public ToeicPart4Knowledge(KnowledgeTopicId knowledgeTopicId)
    {
        KnowledgeTopicId = knowledgeTopicId;
    }
}
