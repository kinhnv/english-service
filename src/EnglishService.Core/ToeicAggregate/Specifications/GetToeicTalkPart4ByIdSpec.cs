namespace EnglishService.Core.ToeicAggregate.Specifications;

public class GetToeicTalkPart4ByIdSpec : SingleResultSpecification<ToeicTalkPart4>
{
    public GetToeicTalkPart4ByIdSpec(ToeicTalkPart4Id id)
    {
        Query
            .Where(q => q.Id == id)
            .Include(q => q.Questions)
            .ThenInclude(q => q.Answers)
            .Include(q => q.ToeicPart4Tags)
            .ThenInclude(qt => qt.Tag)
            .Include(q => q.KnowledgeLinks);
    }
}
