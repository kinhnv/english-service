using IResult = Microsoft.AspNetCore.Http.IResult;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Web.Toeic;

// Part 3 — Conversations and Part 4 — Short talks: transcript (+ audio), 3 questions of 4 answers. Same model; the JSON
// names differ (conversationText / talkText) and Part 3 lists its tags as names.

public class Part3Request
{
  public int Id { get; set; }
  public string? Audio { get; set; }
  public bool RemoveAudio { get; set; }
  public string ConversationText { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public int[] TagIds { get; set; } = [];
  public int[] KnowledgeTopicIds { get; set; } = [];
  public List<QuestionIn> Questions { get; set; } = [];

  public ToeicItemInput Input() => new(ToeicTranscript.Content(ConversationText, Audio, Explanation, Questions), TagIds, KnowledgeTopicIds, RemoveAudio);
}

public class Part4Request
{
  public int Id { get; set; }
  public string? Audio { get; set; }
  public bool RemoveAudio { get; set; }
  public string TalkText { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public int[] TagIds { get; set; } = [];
  public int[] KnowledgeTopicIds { get; set; } = [];
  public List<QuestionIn> Questions { get; set; } = [];

  public ToeicItemInput Input() => new(ToeicTranscript.Content(TalkText, Audio, Explanation, Questions), TagIds, KnowledgeTopicIds, RemoveAudio);
}

public class Part3ImportItem
{
  public string? Audio { get; set; }
  public string ConversationText { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public string[] Tags { get; set; } = [];
  public List<QuestionIn> Questions { get; set; } = [];
}

public class Part3ImportRequest
{
  public bool SkipErrors { get; set; }
  public List<Part3ImportItem> Conversations { get; set; } = [];
}

public class Part4ImportItem
{
  public string? Audio { get; set; }
  public string TalkText { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public string[] Tags { get; set; } = [];
  public List<QuestionIn> Questions { get; set; } = [];
}

public class Part4ImportRequest
{
  public bool SkipErrors { get; set; }
  public List<Part4ImportItem> Talks { get; set; } = [];
}

public record Part3Summary(int Id, bool HasAudio, string ConversationTextPreview, IEnumerable<string> Tags, int QuestionCount);
public record Part3Detail(int Id, bool HasAudio, string ConversationText, string? Explanation, IEnumerable<TagOut> Tags, IEnumerable<TopicOut> KnowledgeTopics, IEnumerable<QuestionOut> Questions);
public record Part3ImportOut(int Imported, int Skipped, IEnumerable<ImportError> Errors, IEnumerable<Part3Detail> ImportedConversations);

public record Part4Summary(int Id, bool HasAudio, string TalkTextPreview, IEnumerable<TagOut> Tags, int QuestionCount);
public record Part4Detail(int Id, bool HasAudio, string TalkText, string? Explanation, IEnumerable<TagOut> Tags, IEnumerable<QuestionOut> Questions, IEnumerable<TopicOut> KnowledgeTopics);
public record Part4ImportOut(int Imported, int Skipped, IEnumerable<ImportError> Errors, IEnumerable<Part4Detail> ImportedTalks);

public static class ToeicTranscript
{
  public const string Part3Path = "/api/toeic/toeic-conversation-part3s";
  public const string Part4Path = "/api/toeic/toeic-talk-part4s";

  public static ToeicContent Content(string? text, string? audio, string? explanation, IEnumerable<QuestionIn> questions) =>
    new(null, text, null, ToeicHttp.ParseFile(audio), explanation, [], QuestionIn.Content(questions));

  public static Part3Detail Part3(ToeicItemDto d) =>
    new(d.Id, d.HasAudio, d.Text ?? string.Empty, d.Explanation, ToeicHttp.Tags(d.Tags), ToeicHttp.Topics(d), QuestionOut.From(d));

  public static Part4Detail Part4(ToeicItemDto d) =>
    new(d.Id, d.HasAudio, d.Text ?? string.Empty, d.Explanation, ToeicHttp.Tags(d.Tags), QuestionOut.From(d), ToeicHttp.Topics(d));
}

public class CreatePart3(IMediator m) : Endpoint<Part3Request, IResult>
{
  public override void Configure() { Post(ToeicTranscript.Part3Path); Tags("Toeic.Part3"); Summary(s => s.Summary = "Create a Part 3 conversation with its 3 questions"); }
  public override Task<IResult> ExecuteAsync(Part3Request r, CancellationToken ct) => ToeicHttp.Create(m, ToeicPart.Part3, ToeicTranscript.Part3Path, r.Input(), ct);
}

public class UpdatePart3(IMediator m) : Endpoint<Part3Request, IResult>
{
  public override void Configure() { Put(ToeicTranscript.Part3Path + "/{Id}"); Tags("Toeic.Part3"); Summary(s => s.Summary = "Update a Part 3 conversation"); }
  public override Task<IResult> ExecuteAsync(Part3Request r, CancellationToken ct) => ToeicHttp.Update(m, ToeicPart.Part3, r.Id, r.Input(), ct);
}

public class DeletePart3(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Delete(ToeicTranscript.Part3Path + "/{Id}"); Tags("Toeic.Part3"); Summary(s => s.Summary = "Delete a Part 3 conversation"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Delete(m, ToeicPart.Part3, r.Id, ct);
}

public class GetPart3(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Get(ToeicTranscript.Part3Path + "/{Id}"); Tags("Toeic.Part3"); Summary(s => s.Summary = "Get a Part 3 conversation with questions and answers"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Get(m, ToeicPart.Part3, r.Id, ToeicTranscript.Part3, ct);
}

public class ListPart3(IMediator m) : Endpoint<ToeicListRequest, IResult>
{
  public override void Configure() { Get(ToeicTranscript.Part3Path); Tags("Toeic.Part3"); Summary(s => s.Summary = "List Part 3 conversations (search, tags = all of, paged)"); }
  public override Task<IResult> ExecuteAsync(ToeicListRequest r, CancellationToken ct) =>
    ToeicHttp.List(m, ToeicPart.Part3, r, s => new Part3Summary(s.Id, s.HasAudio, ToeicHttp.Preview(s.Text), s.Tags.Select(t => t.Name), s.QuestionCount), ct);
}

public class ImportPart3(IMediator m) : Endpoint<Part3ImportRequest, IResult>
{
  public override void Configure() { Post(ToeicTranscript.Part3Path + "/import"); Tags("Toeic.Part3"); Summary(s => s.Summary = "Import Part 3 conversations"); }
  public override Task<IResult> ExecuteAsync(Part3ImportRequest r, CancellationToken ct) => Run(m, r, ct);

  public static Task<IResult> Run(IMediator m, Part3ImportRequest r, CancellationToken ct) =>
    ToeicHttp.Import(m, ToeicPart.Part3,
      r.Conversations.Select(c => new ToeicImportItem(ToeicTranscript.Content(c.ConversationText, c.Audio, c.Explanation, c.Questions), c.Tags, c.ConversationText)).ToList(),
      r.SkipErrors, "Conversation", x => new Part3ImportOut(x.Imported, x.Skipped, x.Errors, x.ImportedItems.Select(ToeicTranscript.Part3)), ct);
}

public class CreatePart4(IMediator m) : Endpoint<Part4Request, IResult>
{
  public override void Configure() { Post(ToeicTranscript.Part4Path); Tags("Toeic.Part4"); Summary(s => s.Summary = "Create a Part 4 talk with its 3 questions"); }
  public override Task<IResult> ExecuteAsync(Part4Request r, CancellationToken ct) => ToeicHttp.Create(m, ToeicPart.Part4, ToeicTranscript.Part4Path, r.Input(), ct);
}

public class UpdatePart4(IMediator m) : Endpoint<Part4Request, IResult>
{
  public override void Configure() { Put(ToeicTranscript.Part4Path + "/{Id}"); Tags("Toeic.Part4"); Summary(s => s.Summary = "Update a Part 4 talk"); }
  public override Task<IResult> ExecuteAsync(Part4Request r, CancellationToken ct) => ToeicHttp.Update(m, ToeicPart.Part4, r.Id, r.Input(), ct);
}

public class DeletePart4(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Delete(ToeicTranscript.Part4Path + "/{Id}"); Tags("Toeic.Part4"); Summary(s => s.Summary = "Delete a Part 4 talk"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Delete(m, ToeicPart.Part4, r.Id, ct);
}

public class GetPart4(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Get(ToeicTranscript.Part4Path + "/{Id}"); Tags("Toeic.Part4"); Summary(s => s.Summary = "Get a Part 4 talk with questions and answers"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Get(m, ToeicPart.Part4, r.Id, ToeicTranscript.Part4, ct);
}

public class ListPart4(IMediator m) : Endpoint<ToeicListRequest, IResult>
{
  public override void Configure() { Get(ToeicTranscript.Part4Path); Tags("Toeic.Part4"); Summary(s => s.Summary = "List Part 4 talks (search, tags = all of, paged)"); }
  public override Task<IResult> ExecuteAsync(ToeicListRequest r, CancellationToken ct) =>
    ToeicHttp.List(m, ToeicPart.Part4, r, s => new Part4Summary(s.Id, s.HasAudio, ToeicHttp.Preview(s.Text), ToeicHttp.Tags(s.Tags), s.QuestionCount), ct);
}

public class ImportPart4(IMediator m) : Endpoint<Part4ImportRequest, IResult>
{
  public override void Configure() { Post(ToeicTranscript.Part4Path + "/import"); Tags("Toeic.Part4"); Summary(s => s.Summary = "Import Part 4 talks"); }
  public override Task<IResult> ExecuteAsync(Part4ImportRequest r, CancellationToken ct) => Run(m, r, ct);

  public static Task<IResult> Run(IMediator m, Part4ImportRequest r, CancellationToken ct) =>
    ToeicHttp.Import(m, ToeicPart.Part4,
      r.Talks.Select(t => new ToeicImportItem(ToeicTranscript.Content(t.TalkText, t.Audio, t.Explanation, t.Questions), t.Tags, t.TalkText)).ToList(),
      r.SkipErrors, "Talk", x => new Part4ImportOut(x.Imported, x.Skipped, x.Errors, x.ImportedItems.Select(ToeicTranscript.Part4)), ct);
}
