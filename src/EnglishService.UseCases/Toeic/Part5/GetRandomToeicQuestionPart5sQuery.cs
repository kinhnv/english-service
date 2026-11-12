using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part5;

public record ToeicQuestionPart5WithAnswersDto(
    int Id,
    string Text,
    string? Explanation,
    IEnumerable<QuestionTagRefDto> Tags,
    IEnumerable<ToeicAnswerDto> Answers,
    IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics);

public record GetRandomToeicQuestionPart5sQuery(int[] TagIds, int Count)
    : IQuery<Result<IEnumerable<ToeicQuestionPart5WithAnswersDto>>>;

public class GetRandomToeicQuestionPart5sHandler(IGetRandomToeicQuestionPart5sService _service, ICurrentUserService _currentUserService)
    : IQueryHandler<GetRandomToeicQuestionPart5sQuery, Result<IEnumerable<ToeicQuestionPart5WithAnswersDto>>>
{
    public async ValueTask<Result<IEnumerable<ToeicQuestionPart5WithAnswersDto>>> Handle(
        GetRandomToeicQuestionPart5sQuery query, CancellationToken ct)
    {
        var userId = await _currentUserService.GetCurrentUserIdAsync(ct);
        var count = Math.Min(query.Count, 100);
        var dtos = await _service.GetRandomAsync(userId, query.TagIds, count, ct);
        return Result.Success(dtos);
    }
}
