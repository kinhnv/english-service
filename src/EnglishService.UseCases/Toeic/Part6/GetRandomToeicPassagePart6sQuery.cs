using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part6;

public record GetRandomToeicPassagePart6sQuery(int[]? TagIds, int Count)
    : IQuery<Result<List<ToeicPassagePart6WithQuestionsDto>>>;

public class GetRandomToeicPassagePart6sHandler(IGetRandomToeicPassagePart6sService _service)
    : IQueryHandler<GetRandomToeicPassagePart6sQuery, Result<List<ToeicPassagePart6WithQuestionsDto>>>
{
    public async ValueTask<Result<List<ToeicPassagePart6WithQuestionsDto>>> Handle(
        GetRandomToeicPassagePart6sQuery query, CancellationToken ct)
    {
        if (query.Count > 20)
            return Result.Invalid(new ValidationError("Count must not exceed 20."));

        var passages = await _service.GetRandomAsync(query.TagIds, query.Count, userId: 1, ct);
        return Result.Success(passages);
    }
}
