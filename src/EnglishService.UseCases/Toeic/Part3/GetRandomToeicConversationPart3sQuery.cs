using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Part3;

public record GetRandomToeicConversationPart3sQuery(int[]? TagIds, int Count)
    : IQuery<Result<List<ToeicConversationPart3DetailDto>>>;

public class GetRandomToeicConversationPart3sHandler(IGetRandomToeicConversationPart3sService _service)
    : IQueryHandler<GetRandomToeicConversationPart3sQuery, Result<List<ToeicConversationPart3DetailDto>>>
{
    public async ValueTask<Result<List<ToeicConversationPart3DetailDto>>> Handle(
        GetRandomToeicConversationPart3sQuery query, CancellationToken ct)
    {
        if (query.Count > 20)
            return Result.Invalid(new ValidationError("Count must not exceed 20."));

        var conversations = await _service.GetRandomAsync(query.TagIds, query.Count, userId: 1, ct);
        return Result.Success(conversations);
    }
}
