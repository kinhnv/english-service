using EnglishService.Core.UserAggregate;

namespace EnglishService.Core.ToeicAggregate.Specifications;

public class ToeicPassageSetPart7sByQuestionIdsSpec : Specification<ToeicPassageSetPart7>
{
    public ToeicPassageSetPart7sByQuestionIdsSpec(IEnumerable<ToeicQuestionPart7Id> questionIds)
    {
        Query.Where(p => p.Questions.Any(q => questionIds.Contains(q.Id)));
        Query.Include(p => p.Questions)
            .ThenInclude(q => q.Answers);
    }
}

public class UserToeicPart7QuestionScoreByUserAndQuestionSpec : Specification<UserToeicPart7QuestionScore>
{
    public UserToeicPart7QuestionScoreByUserAndQuestionSpec(UserId userId, ToeicQuestionPart7Id questionId)
    {
        Query.Where(s => s.UserId == userId && s.ToeicQuestionPart7Id == questionId);
    }
}

public class UserToeicPart7QuestionScoresByUserAndQuestionsSpec : Specification<UserToeicPart7QuestionScore>
{
    public UserToeicPart7QuestionScoresByUserAndQuestionsSpec(UserId userId, IEnumerable<ToeicQuestionPart7Id> questionIds)
    {
        Query.Where(s => s.UserId == userId && questionIds.Contains(s.ToeicQuestionPart7Id));
    }
}
