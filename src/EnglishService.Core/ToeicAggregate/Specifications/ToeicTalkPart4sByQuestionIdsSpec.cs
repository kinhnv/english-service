using EnglishService.Core.UserAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicTalkPart4sByQuestionIdsSpec : Specification<ToeicTalkPart4>
{
    public ToeicTalkPart4sByQuestionIdsSpec(IEnumerable<ToeicQuestionPart4Id> questionIds)
    {
        Query.Where(t => t.Questions.Any(q => questionIds.Contains(q.Id)));
        Query.Include(t => t.Questions)
            .ThenInclude(q => q.Answers);
    }
}

public class UserToeicPart4QuestionScoreByUserAndQuestionSpec : Specification<UserToeicPart4QuestionScore>
{
    public UserToeicPart4QuestionScoreByUserAndQuestionSpec(UserId userId, ToeicQuestionPart4Id questionId)
    {
        Query.Where(s => s.UserId == userId && s.ToeicQuestionPart4Id == questionId);
    }
}

public class UserToeicPart4QuestionScoresByUserAndQuestionsSpec : Specification<UserToeicPart4QuestionScore>
{
    public UserToeicPart4QuestionScoresByUserAndQuestionsSpec(UserId userId, IEnumerable<ToeicQuestionPart4Id> questionIds)
    {
        Query.Where(s => s.UserId == userId && questionIds.Contains(s.ToeicQuestionPart4Id));
    }
}
