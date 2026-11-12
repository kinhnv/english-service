using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart6Knowledge
{
    public ToeicPassagePart6Id ToeicPassagePart6Id { get; private set; }
    public KnowledgeTopicId KnowledgeTopicId { get; private set; }
    public KnowledgeTopic? KnowledgeTopic { get; private set; }

    public ToeicPart6Knowledge(ToeicPassagePart6Id toeicPassagePart6Id, KnowledgeTopicId knowledgeTopicId)
    {
        ToeicPassagePart6Id = toeicPassagePart6Id;
        KnowledgeTopicId = knowledgeTopicId;
    }
}
