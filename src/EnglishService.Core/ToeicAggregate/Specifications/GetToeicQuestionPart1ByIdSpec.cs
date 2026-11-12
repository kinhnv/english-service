namespace EnglishService.Core.ToeicAggregate.Specifications;

public class GetToeicQuestionPart1ByIdSpec : SingleResultSpecification<ToeicQuestionPart1>
{
    public GetToeicQuestionPart1ByIdSpec(ToeicQuestionPart1Id id)
    {
        Query
            .Where(q => q.Id == id)
            .Include(q => q.Answers)
            .Include(q => q.ToeicQuestionPart1Tags)
            .ThenInclude(qt => qt.Tag)
            .Include(q => q.KnowledgeLinks)
            .ThenInclude(k => k.KnowledgeTopic);
    }
}
