using EnglishService.Core.UserAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart1sByIdsSpec : Specification<ToeicQuestionPart1>
{
    public ToeicQuestionPart1sByIdsSpec(IEnumerable<ToeicQuestionPart1Id> questionIds)
    {
        Query.Where(q => questionIds.Contains(q.Id));
        Query.Include(q => q.Answers);
    }
}

public class UserToeicPart1QuestionScoreByUserAndQuestionSpec : Specification<UserToeicPart1QuestionScore>
{
    public UserToeicPart1QuestionScoreByUserAndQuestionSpec(UserId userId, ToeicQuestionPart1Id questionId)
    {
        Query.Where(s => s.UserId == userId && s.ToeicQuestionPart1Id == questionId);
    }
}
