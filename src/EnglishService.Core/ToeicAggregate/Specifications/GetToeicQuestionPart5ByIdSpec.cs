namespace EnglishService.Core.ToeicAggregate.Specifications;

public class GetToeicQuestionPart5ByIdSpec : SingleResultSpecification<ToeicQuestionPart5>
{
    public GetToeicQuestionPart5ByIdSpec(ToeicQuestionPart5Id id)
    {
        Query
            .Where(q => q.Id == id)
            .Include(q => q.Answers)
            .Include(q => q.ToeicQuestionPart5Tags)
            .ThenInclude(qt => qt.Tag)
            .Include(q => q.KnowledgeLinks)
            .ThenInclude(k => k.KnowledgeTopic);
    }
}
