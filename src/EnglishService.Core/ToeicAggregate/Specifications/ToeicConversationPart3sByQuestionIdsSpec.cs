using EnglishService.Core.UserAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicConversationPart3sByQuestionIdsSpec : Specification<ToeicConversationPart3>
{
    public ToeicConversationPart3sByQuestionIdsSpec(IEnumerable<ToeicQuestionPart3Id> questionIds)
    {
        Query.Where(c => c.Questions.Any(q => questionIds.Contains(q.Id)));
        Query.Include(c => c.Questions)
            .ThenInclude(q => q.Answers);
    }
}

public class UserToeicPart3QuestionScoreByUserAndQuestionSpec : Specification<UserToeicPart3QuestionScore>
{
    public UserToeicPart3QuestionScoreByUserAndQuestionSpec(UserId userId, ToeicQuestionPart3Id questionId)
    {
        Query.Where(s => s.UserId == userId && s.ToeicQuestionPart3Id == questionId);
    }
}
