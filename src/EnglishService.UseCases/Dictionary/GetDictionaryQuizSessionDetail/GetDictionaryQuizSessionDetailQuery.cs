using Ardalis.Result;
using Mediator;

namespace EnglishService.UseCases.Dictionary.GetDictionaryQuizSessionDetail;

public record GetDictionaryQuizSessionDetailQuery(int SessionId)
    : IQuery<Result<DictionaryQuizSessionDetailDto>>;

public class GetDictionaryQuizSessionDetailHandler(
    IGetDictionaryQuizSessionDetailQueryService _queryService,
    ICurrentUserService _currentUserService)
    : IQueryHandler<GetDictionaryQuizSessionDetailQuery, Result<DictionaryQuizSessionDetailDto>>
{
    public async ValueTask<Result<DictionaryQuizSessionDetailDto>> Handle(
        GetDictionaryQuizSessionDetailQuery query, CancellationToken ct)
    {
        var userId = await _currentUserService.GetCurrentUserIdAsync(ct);
        var dto = await _queryService.GetAsync(query.SessionId, userId, ct);
        if (dto is null)
            return Result.NotFound();

        return Result.Success(dto);
    }
}
