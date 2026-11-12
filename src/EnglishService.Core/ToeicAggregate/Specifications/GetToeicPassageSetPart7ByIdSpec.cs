namespace EnglishService.Core.ToeicAggregate.Specifications;

public class GetToeicPassageSetPart7ByIdSpec : SingleResultSpecification<ToeicPassageSetPart7>
{
    public GetToeicPassageSetPart7ByIdSpec(ToeicPassageSetPart7Id id)
    {
        Query
            .Where(s => s.Id == id)
            .Include(s => s.Passages)
            .Include(s => s.Questions)
            .ThenInclude(q => q.Answers)
            .Include(s => s.ToeicPart7Tags)
            .ThenInclude(t => t.Tag)
            .Include(s => s.KnowledgeLinks)
            .ThenInclude(k => k.KnowledgeTopic);
    }
}
