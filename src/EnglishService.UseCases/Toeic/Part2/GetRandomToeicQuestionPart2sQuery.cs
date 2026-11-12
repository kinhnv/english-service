using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part2;

public record GetRandomToeicQuestionPart2sQuery(int[]? TagIds, int Count)
    : IQuery<Result<IEnumerable<ToeicQuestionPart2WithAnswersDto>>>;

public class GetRandomToeicQuestionPart2sHandler(
    IGetRandomToeicQuestionPart2sService _randomService,
    ICurrentUserService _currentUserService)
    : IQueryHandler<GetRandomToeicQuestionPart2sQuery, Result<IEnumerable<ToeicQuestionPart2WithAnswersDto>>>
{
    public async ValueTask<Result<IEnumerable<ToeicQuestionPart2WithAnswersDto>>> Handle(
        GetRandomToeicQuestionPart2sQuery query, CancellationToken ct)
    {
        var userId = await _currentUserService.GetCurrentUserIdAsync(ct);
        var count = Math.Min(query.Count, 100);
        var questions = await _randomService.GetRandomAsync(userId, query.TagIds, count, ct);
        return Result.Success(questions);
    }
}
