using EnglishService.Core.UserAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicQuestionPart2sByIdsSpec : Specification<ToeicQuestionPart2>
{
    public ToeicQuestionPart2sByIdsSpec(IEnumerable<ToeicQuestionPart2Id> questionIds)
    {
        Query.Where(q => questionIds.Contains(q.Id));
        Query.Include(q => q.Answers);
    }
}

public class UserToeicPart2QuestionScoreByUserAndQuestionSpec : Specification<UserToeicPart2QuestionScore>
{
    public UserToeicPart2QuestionScoreByUserAndQuestionSpec(UserId userId, ToeicQuestionPart2Id questionId)
    {
        Query.Where(s => s.UserId == userId && s.ToeicQuestionPart2Id == questionId);
    }
}
