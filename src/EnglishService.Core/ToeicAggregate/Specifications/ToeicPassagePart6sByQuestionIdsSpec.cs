using EnglishService.Core.UserAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicPassagePart6sByQuestionIdsSpec : Specification<ToeicPassagePart6>
{
    public ToeicPassagePart6sByQuestionIdsSpec(IEnumerable<ToeicQuestionPart6Id> questionIds)
    {
        Query.Where(p => p.Questions.Any(q => questionIds.Contains(q.Id)));
        Query.Include(p => p.Questions)
            .ThenInclude(q => q.Answers);
    }
}

public class UserToeicPart6QuestionScoreByUserAndQuestionSpec : Specification<UserToeicPart6QuestionScore>
{
    public UserToeicPart6QuestionScoreByUserAndQuestionSpec(UserId userId, ToeicQuestionPart6Id questionId)
    {
        Query.Where(s => s.UserId == userId && s.ToeicQuestionPart6Id == questionId);
    }
}

public class UserToeicPart6QuestionScoresByUserAndQuestionsSpec : Specification<UserToeicPart6QuestionScore>
{
    public UserToeicPart6QuestionScoresByUserAndQuestionsSpec(UserId userId, IEnumerable<ToeicQuestionPart6Id> questionIds)
    {
        Query.Where(s => s.UserId == userId && questionIds.Contains(s.ToeicQuestionPart6Id));
    }
}
