using Ardalis.Result;
using Mediator;
using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.UseCases.Dictionary;

public record DictionaryWordSummaryDto(int Id, string Word, string WordType);

public record DictionaryWordDetailDto(
    int Id,
    string Word,
    string WordType,
    string? Pronunciation,
    string VietnameseMeaning,
    int? RootWordId,
    DictionaryWordSummaryDto? RootWord,
    IReadOnlyList<DictionaryWordSummaryDto> DerivedWords,
    IReadOnlyList<DictionaryWordTagDto> Tags,
    IReadOnlyList<WordToeicQuestionDto> ToeicQuestions);

/// <summary>A TOEIC question linked to the word (n-n): its part, item and text.</summary>
public record WordToeicQuestionDto(int Part, int ItemId, int QuestionId, string? QuestionText);

public record GetDictionaryWordQuery(DictionaryWordId Id) : IQuery<Result<DictionaryWordDetailDto>>;

public class GetDictionaryWordHandler(IGetDictionaryWordByIdQueryService _queryService)
    : IQueryHandler<GetDictionaryWordQuery, Result<DictionaryWordDetailDto>>
{
    public async ValueTask<Result<DictionaryWordDetailDto>> Handle(GetDictionaryWordQuery query, CancellationToken ct)
    {
        var dto = await _queryService.GetByIdAsync(query.Id, ct);
        if (dto == null) return Result.NotFound();
        return Result.Success(dto);
    }
}
