namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicSessionsByPart1QuestionIdSpec : Specification<ToeicSession>
{
    public ToeicSessionsByPart1QuestionIdSpec(ToeicQuestionPart1Id questionId)
    {
        Query.Where(s => s.Part1Answers.Any(a => a.ToeicQuestionPart1Id == questionId));
    }
}
