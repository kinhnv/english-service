using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart5Knowledge
{
    public ToeicQuestionPart5Id ToeicQuestionPart5Id { get; private set; }
    public KnowledgeTopicId KnowledgeTopicId { get; private set; }
    public KnowledgeTopic? KnowledgeTopic { get; private set; }

    public ToeicQuestionPart5Knowledge(KnowledgeTopicId knowledgeTopicId)
    {
        KnowledgeTopicId = knowledgeTopicId;
    }
}
