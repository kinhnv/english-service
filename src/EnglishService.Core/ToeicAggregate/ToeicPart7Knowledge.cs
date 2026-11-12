using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart7Knowledge
{
    public ToeicPassageSetPart7Id ToeicPassageSetPart7Id { get; private set; }
    public KnowledgeTopicId KnowledgeTopicId { get; private set; }
    public KnowledgeTopic? KnowledgeTopic { get; private set; }

    public ToeicPart7Knowledge(KnowledgeTopicId knowledgeTopicId)
    {
        KnowledgeTopicId = knowledgeTopicId;
    }
}
