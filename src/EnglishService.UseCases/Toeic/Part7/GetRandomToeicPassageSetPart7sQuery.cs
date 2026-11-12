using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part7;

public record GetRandomToeicPassageSetPart7sQuery(int[]? TagIds, int Count)
    : IQuery<Result<List<ToeicPassageSetPart7WithQuestionsDto>>>;

public class GetRandomToeicPassageSetPart7sHandler(IGetRandomToeicPassageSetPart7sService _service)
    : IQueryHandler<GetRandomToeicPassageSetPart7sQuery, Result<List<ToeicPassageSetPart7WithQuestionsDto>>>
{
    public async ValueTask<Result<List<ToeicPassageSetPart7WithQuestionsDto>>> Handle(
        GetRandomToeicPassageSetPart7sQuery query, CancellationToken ct)
    {
        if (query.Count > 20)
            return Result.Invalid(new ValidationError("Count must not exceed 20."));

        var sets = await _service.GetRandomAsync(query.TagIds, query.Count, userId: 1, ct);
        return Result.Success(sets);
    }
}
