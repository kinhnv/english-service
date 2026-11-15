using IResult = Microsoft.AspNetCore.Http.IResult;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Web.Toeic;

public class WordLinkIn
{
  public int ItemId { get; set; }
  /// <summary>Position of the question in its item (0-based, as orderIndex in responses).</summary>
  public int OrderIndex { get; set; }
  public int[] WordIds { get; set; } = [];
}

public class LinkWordsRequest
{
  public int Part { get; set; }
  public List<WordLinkIn> Links { get; set; } = [];
}

public record LinkWordsOut(int Updated);

/// <summary>PUT /api/toeic/word-links — set the dictionary words of many existing questions at once (replaces each
/// listed question's words; other questions and all other fields untouched). All or nothing.</summary>
public class LinkToeicWords(IMediator m) : Endpoint<LinkWordsRequest, IResult>
{
  public override void Configure() { Put("/api/toeic/word-links"); Tags("Toeic.Words"); Summary(s => s.Summary = "Set the dictionary words of existing TOEIC questions (bulk)"); }

  public override async Task<IResult> ExecuteAsync(LinkWordsRequest r, CancellationToken ct)
  {
    if (!ToeicPart.TryFromValue(r.Part, out var part))
      return TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["Part"] = ["Part must be 1–7."] });
    var result = await m.Send(new LinkToeicWordsCommand(part, r.Links.Select(l => new ToeicWordLink(l.ItemId, l.OrderIndex, l.WordIds)).ToList()), ct);
    return result.IsSuccess ? TypedResults.Ok(new LinkWordsOut(result.Value)) : ToeicHttp.Problem(result);
  }
}
