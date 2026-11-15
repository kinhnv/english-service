using IResult = Microsoft.AspNetCore.Http.IResult;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Web.Toeic;

// Part 1 — Photographs: image (+ audio), one question with 4 answers.

public class Part1Request
{
  public int Id { get; set; }
  /// <summary>Data URL of the photograph (data:image/png;base64,…). Required on create; omitted on update keeps it.</summary>
  public string? Image { get; set; }
  /// <summary>Data URL of the audio file; omitted keeps the stored audio, <see cref="RemoveAudio"/> drops it.</summary>
  public string? Audio { get; set; }
  public bool RemoveAudio { get; set; }
  public string? Explanation { get; set; }
  public int[] TagIds { get; set; } = [];
  public int[] KnowledgeTopicIds { get; set; } = [];
  public int[] WordIds { get; set; } = [];
  public List<AnswerIn> Answers { get; set; } = [];

  public ToeicItemInput Input() => new(ToeicPart1.Content(Image, Audio, Explanation, Answers, WordIds), TagIds, KnowledgeTopicIds, RemoveAudio);
}

public class Part1ImportItem
{
  public string? Image { get; set; }
  public string? Audio { get; set; }
  public string? Explanation { get; set; }
  public string[] Tags { get; set; } = [];
  public List<AnswerIn> Answers { get; set; } = [];
}

public class Part1ImportRequest
{
  public bool SkipErrors { get; set; }
  public List<Part1ImportItem> Questions { get; set; } = [];
}

public record Part1Summary(int Id, bool HasImage, bool HasAudio, string? Explanation, IEnumerable<TagOut> Tags);
public record Part1Detail(int Id, bool HasImage, bool HasAudio, string? Explanation, IEnumerable<TagOut> Tags, IEnumerable<AnswerOut> Answers, IEnumerable<WordOut> Words, IEnumerable<TopicOut> KnowledgeTopics);
public record Part1ImportOut(int Imported, int Skipped, IEnumerable<ImportError> Errors);

public static class ToeicPart1
{
  public const string Path = "/api/toeic/toeic-question-part1s";
  public static readonly ToeicPart Part = ToeicPart.Part1;

  public static ToeicContent Content(string? image, string? audio, string? explanation, IEnumerable<AnswerIn> answers, int[]? wordIds = null) =>
    new(null, null, ToeicHttp.ParseFile(image), ToeicHttp.ParseFile(audio), explanation, [], [new ToeicQuestionContent(null, null, ToeicHttp.Answers(answers), wordIds)]);

  public static Part1Detail Detail(ToeicItemDto d) =>
    new(d.Id, d.HasImage, d.HasAudio, d.Explanation, ToeicHttp.Tags(d.Tags), ToeicHttp.Answers(d.Questions[0]), ToeicHttp.Words(d.Questions[0]), ToeicHttp.Topics(d));
}

public class CreatePart1(IMediator m) : Endpoint<Part1Request, IResult>
{
  public override void Configure() { Post(ToeicPart1.Path); Tags("Toeic.Part1"); Summary(s => s.Summary = "Create a Part 1 (photograph) question"); }
  public override Task<IResult> ExecuteAsync(Part1Request r, CancellationToken ct) => ToeicHttp.Create(m, ToeicPart1.Part, ToeicPart1.Path, r.Input(), ct);
}

public class UpdatePart1(IMediator m) : Endpoint<Part1Request, IResult>
{
  public override void Configure() { Put(ToeicPart1.Path + "/{Id}"); Tags("Toeic.Part1"); Summary(s => s.Summary = "Update a Part 1 question"); }
  public override Task<IResult> ExecuteAsync(Part1Request r, CancellationToken ct) => ToeicHttp.Update(m, ToeicPart1.Part, r.Id, r.Input(), ct);
}

public class DeletePart1(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Delete(ToeicPart1.Path + "/{Id}"); Tags("Toeic.Part1"); Summary(s => s.Summary = "Delete a Part 1 question"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Delete(m, ToeicPart1.Part, r.Id, ct);
}

public class GetPart1(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Get(ToeicPart1.Path + "/{Id}"); Tags("Toeic.Part1"); Summary(s => s.Summary = "Get a Part 1 question with answers"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Get(m, ToeicPart1.Part, r.Id, ToeicPart1.Detail, ct);
}

public class ListPart1(IMediator m) : Endpoint<ToeicListRequest, IResult>
{
  public override void Configure() { Get(ToeicPart1.Path); Tags("Toeic.Part1"); Summary(s => s.Summary = "List Part 1 questions (search, tags = all of, paged)"); }
  public override Task<IResult> ExecuteAsync(ToeicListRequest r, CancellationToken ct) =>
    ToeicHttp.List(m, ToeicPart1.Part, r, s => new Part1Summary(s.Id, s.HasImage, s.HasAudio, s.Explanation, ToeicHttp.Tags(s.Tags)), ct);
}

public class ImportPart1(IMediator m) : Endpoint<Part1ImportRequest, IResult>
{
  public override void Configure() { Post(ToeicPart1.Path + "/import"); Tags("Toeic.Part1"); Summary(s => s.Summary = "Import Part 1 questions"); }
  public override Task<IResult> ExecuteAsync(Part1ImportRequest r, CancellationToken ct) => Run(m, r, ct);

  public static Task<IResult> Run(IMediator m, Part1ImportRequest r, CancellationToken ct) =>
    ToeicHttp.Import(m, ToeicPart1.Part,
      r.Questions.Select(q => new ToeicImportItem(ToeicPart1.Content(q.Image, q.Audio, q.Explanation, q.Answers), q.Tags, q.Explanation ?? string.Empty)).ToList(),
      r.SkipErrors, "Question", x => new Part1ImportOut(x.Imported, x.Skipped, x.Errors), ct);
}
