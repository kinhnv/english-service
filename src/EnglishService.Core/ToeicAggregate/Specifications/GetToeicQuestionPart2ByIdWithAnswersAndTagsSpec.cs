namespace EnglishService.Core.ToeicAggregate.Specifications;

public class GetToeicQuestionPart2ByIdWithAnswersAndTagsSpec : SingleResultSpecification<ToeicQuestionPart2>
{
    public GetToeicQuestionPart2ByIdWithAnswersAndTagsSpec(ToeicQuestionPart2Id id)
    {
        Query
            .Where(q => q.Id == id)
            .Include(q => q.Answers)
            .Include(q => q.ToeicQuestionPart2Tags)
            .ThenInclude(qt => qt.Tag)
            .Include(q => q.KnowledgeLinks);
    }
}
