using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part4;

public record GetRandomToeicTalkPart4sQuery(int[]? TagIds, int Count)
    : IQuery<Result<List<ToeicTalkPart4WithQuestionsDto>>>;

public class GetRandomToeicTalkPart4sHandler(IGetRandomToeicTalkPart4sService _service)
    : IQueryHandler<GetRandomToeicTalkPart4sQuery, Result<List<ToeicTalkPart4WithQuestionsDto>>>
{
    public async ValueTask<Result<List<ToeicTalkPart4WithQuestionsDto>>> Handle(
        GetRandomToeicTalkPart4sQuery query, CancellationToken ct)
    {
        if (query.Count > 20)
            return Result.Invalid(new ValidationError("Count must not exceed 20."));

        var talks = await _service.GetRandomAsync(query.TagIds, query.Count, userId: 1, ct);
        return Result.Success(talks);
    }
}
