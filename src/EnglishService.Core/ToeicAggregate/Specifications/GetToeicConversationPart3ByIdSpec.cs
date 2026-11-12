using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class GetToeicConversationPart3ByIdSpec : SingleResultSpecification<ToeicConversationPart3>
{
    public GetToeicConversationPart3ByIdSpec(ToeicConversationPart3Id id)
    {
        Query
            .Where(q => q.Id == id)
            .Include(q => q.ToeicPart3Tags)
            .ThenInclude(qt => qt.Tag)
            .Include(q => q.KnowledgeLinks)
            .ThenInclude(k => k.KnowledgeTopic)
            .Include(q => q.Questions)
            .ThenInclude(a => a.Answers);
    }
}
