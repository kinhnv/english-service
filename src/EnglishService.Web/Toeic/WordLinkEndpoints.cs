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

public class ItemTagsIn
{
  public int ItemId { get; set; }
  public int[] TagIds { get; set; } = [];
}

public class TagItemsRequest
{
  public int Part { get; set; }
  public List<ItemTagsIn> Items { get; set; } = [];
}

public record TagItemsOut(int Updated);

/// <summary>PUT /api/toeic/item-tags — set the tags of many existing items at once (replaces each listed item's tags;
/// content, files and question words untouched). All or nothing.</summary>
public class TagToeicItems(IMediator m) : Endpoint<TagItemsRequest, IResult>
{
  public override void Configure() { Put("/api/toeic/item-tags"); Tags("Toeic.Tags"); Summary(s => s.Summary = "Set the tags of existing TOEIC items (bulk)"); }

  public override async Task<IResult> ExecuteAsync(TagItemsRequest r, CancellationToken ct)
  {
    if (!ToeicPart.TryFromValue(r.Part, out var part))
      return TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["Part"] = ["Part must be 1–7."] });
    var result = await m.Send(new TagToeicItemsCommand(part, r.Items.Select(i => new ToeicItemTags(i.ItemId, i.TagIds)).ToList()), ct);
    return result.IsSuccess ? TypedResults.Ok(new TagItemsOut(result.Value)) : ToeicHttp.Problem(result);
  }
}

public class KnowledgeLinkIn
{
  public int ItemId { get; set; }
  public int OrderIndex { get; set; }
  /// <summary>knowledge-service ids (lessons) the question practises.</summary>
  public int[] KnowledgeIds { get; set; } = [];
}

public class LinkKnowledgeRequest
{
  public int Part { get; set; }
  public List<KnowledgeLinkIn> Links { get; set; } = [];
}

/// <summary>PUT /api/toeic/knowledge-links — set the knowledge-service lessons (e.g. grammar points) of many existing
/// questions at once (replaces each listed question's links). All or nothing; knowledge ids are not checked here.</summary>
public class LinkToeicKnowledge(IToeicKnowledgeLinks links) : Endpoint<LinkKnowledgeRequest, IResult>
{
  public override void Configure() { Put("/api/toeic/knowledge-links"); Tags("Toeic.Knowledge"); Summary(s => s.Summary = "Set the knowledge lessons of existing TOEIC questions (bulk)"); }

  public override async Task<IResult> ExecuteAsync(LinkKnowledgeRequest r, CancellationToken ct)
  {
    if (!ToeicPart.TryFromValue(r.Part, out var part))
      return TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["Part"] = ["Part must be 1–7."] });
    var (updated, error) = await links.SetAsync(part, r.Links.Select(l => new ToeicKnowledgeLink(l.ItemId, l.OrderIndex, l.KnowledgeIds)).ToList(), ct);
    return error is null ? TypedResults.Ok(new LinkWordsOut(updated))
      : TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["Links"] = [error] });
  }
}

public class ExplanationIn
{
  public int ItemId { get; set; }
  /// <summary>Position of the question in its item (0-based); omitted/null = the item's own explanation (parts 1, 2, 5).</summary>
  public int? OrderIndex { get; set; }
  /// <summary>Null or blank clears it.</summary>
  public string? Explanation { get; set; }
}

public class SetExplanationsRequest
{
  public int Part { get; set; }
  public List<ExplanationIn> Explanations { get; set; } = [];
}

/// <summary>PUT /api/toeic/explanations — set the explanations of many existing items/questions at once (only the listed
/// ones change; content, files, words and tags untouched). All or nothing.</summary>
public class SetToeicExplanations(IMediator m) : Endpoint<SetExplanationsRequest, IResult>
{
  public override void Configure() { Put("/api/toeic/explanations"); Tags("Toeic.Explanations"); Summary(s => s.Summary = "Set the explanations of existing TOEIC items/questions (bulk)"); }

  public override async Task<IResult> ExecuteAsync(SetExplanationsRequest r, CancellationToken ct)
  {
    if (!ToeicPart.TryFromValue(r.Part, out var part))
      return TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["Part"] = ["Part must be 1–7."] });
    var result = await m.Send(new SetToeicExplanationsCommand(part, r.Explanations.Select(e => new ToeicExplanation(e.ItemId, e.OrderIndex, e.Explanation)).ToList()), ct);
    return result.IsSuccess ? TypedResults.Ok(new LinkWordsOut(result.Value)) : ToeicHttp.Problem(result);
  }
}
