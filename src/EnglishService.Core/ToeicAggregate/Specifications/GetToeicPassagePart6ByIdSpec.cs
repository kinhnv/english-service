namespace EnglishService.Core.ToeicAggregate.Specifications;

public class GetToeicPassagePart6ByIdSpec : SingleResultSpecification<ToeicPassagePart6>
{
    public GetToeicPassagePart6ByIdSpec(ToeicPassagePart6Id id)
    {
        Query
            .Where(q => q.Id == id)
            .Include(q => q.Questions)
            .ThenInclude(q => q.Answers)
            .Include(q => q.ToeicPart6Tags)
            .ThenInclude(qt => qt.Tag)
            .Include(q => q.KnowledgeLinks)
            .ThenInclude(kl => kl.KnowledgeTopic);
    }
}
