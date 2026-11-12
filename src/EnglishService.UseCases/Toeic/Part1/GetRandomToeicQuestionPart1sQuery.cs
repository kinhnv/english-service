using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part1;

public record GetRandomToeicQuestionPart1sQuery(int[]? TagIds, int Count)
    : IQuery<Result<List<ToeicQuestionPart1WithAnswersDto>>>;

public class GetRandomToeicQuestionPart1sHandler(
    IGetRandomToeicQuestionPart1sService _randomService,
    ICurrentUserService _currentUserService)
    : IQueryHandler<GetRandomToeicQuestionPart1sQuery, Result<List<ToeicQuestionPart1WithAnswersDto>>>
{
    public async ValueTask<Result<List<ToeicQuestionPart1WithAnswersDto>>> Handle(
        GetRandomToeicQuestionPart1sQuery query, CancellationToken ct)
    {
        var userId = await _currentUserService.GetCurrentUserIdAsync(ct);
        var count = Math.Min(query.Count, 100);
        var questions = await _randomService.GetRandomAsync(userId, query.TagIds, count, ct);
        return Result.Success(questions);
    }
}
