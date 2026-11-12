using EnglishService.Core.UserAggregate;

namespace EnglishService.UseCases.Dictionary;

public interface IGetDictionaryQuizCandidateWordsQueryService
{
    Task<IReadOnlyList<FlashcardWordDto>> GetCandidatesAsync(UserId userId, int? tagId, string? wordType, CancellationToken ct);
}
