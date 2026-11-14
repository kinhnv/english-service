using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.UseCases.Dictionary;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Dictionary;

public record GetDictionaryWordByIdRequest
{
    public const string Route = "/api/dictionary/words/{Id}";
    public int Id { get; set; }
}

public record GetDictionaryWordByIdResponse(
    int Id,
    string Word,
    string WordType,
    string? Pronunciation,
    string VietnameseMeaning,
    int? RootWordId,
    DictionaryWordSummaryItem? RootWord,
    IReadOnlyList<DictionaryWordSummaryItem> DerivedWords,
    IReadOnlyList<TagItem> Tags,
    IReadOnlyList<WordToeicQuestionItem> ToeicQuestions);

/// <summary>TOEIC question linked to the word (part, item id to open it, question id and text).</summary>
public record WordToeicQuestionItem(int Part, int ItemId, int QuestionId, string? QuestionText);

public record DictionaryWordSummaryItem(int Id, string Word, string WordType);

public class GetDictionaryWordById(IMediator mediator)
    : Endpoint<GetDictionaryWordByIdRequest, Results<Ok<GetDictionaryWordByIdResponse>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get(GetDictionaryWordByIdRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Results<Ok<GetDictionaryWordByIdResponse>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetDictionaryWordByIdRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetDictionaryWordQuery(DictionaryWordId.From(req.Id)), ct);
        return result.ToGetByIdResult(dto => new GetDictionaryWordByIdResponse(
            dto.Id,
            dto.Word,
            dto.WordType,
            dto.Pronunciation,
            dto.VietnameseMeaning,
            dto.RootWordId,
            dto.RootWord != null ? new DictionaryWordSummaryItem(dto.RootWord.Id, dto.RootWord.Word, dto.RootWord.WordType) : null,
            dto.DerivedWords.Select(dw => new DictionaryWordSummaryItem(dw.Id, dw.Word, dw.WordType)).ToList(),
            dto.Tags.Select(t => new TagItem(t.Id, t.Name)).ToList(),
            dto.ToeicQuestions.Select(q => new WordToeicQuestionItem(q.Part, q.ItemId, q.QuestionId, q.QuestionText)).ToList()
        ));
    }
}
