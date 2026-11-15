using IResult = Microsoft.AspNetCore.Http.IResult;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Web.Toeic;

// Part 2 — Question-Response: question text (+ audio), 3 answers.

public class Part2Request
{
  public int Id { get; set; }
  /// <summary>Data URL of the audio file; omitted keeps the stored audio, <see cref="RemoveAudio"/> drops it.</summary>
  public string? Audio { get; set; }
  public bool RemoveAudio { get; set; }
  public string QuestionText { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public int[] TagIds { get; set; } = [];
  public int[] KnowledgeTopicIds { get; set; } = [];
  public int[] WordIds { get; set; } = [];
  public List<AnswerIn> Answers { get; set; } = [];

  public ToeicItemInput Input() => new(ToeicPart2.Content(QuestionText, Audio, Explanation, Answers, WordIds), TagIds, KnowledgeTopicIds, RemoveAudio);
}

public class Part2ImportItem
{
  public string? Audio { get; set; }
  public string QuestionText { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public string[] Tags { get; set; } = [];
  public List<AnswerIn> Answers { get; set; } = [];
}

public class Part2ImportRequest
{
  public bool SkipErrors { get; set; }
  public List<Part2ImportItem> Questions { get; set; } = [];
}

public record Part2Summary(int Id, bool HasAudio, string QuestionText, string? Explanation, IEnumerable<TagOut> Tags);
public record Part2Detail(int Id, bool HasAudio, string QuestionText, string? Explanation, IEnumerable<TagOut> Tags, IEnumerable<AnswerOut> Answers, IEnumerable<WordOut> Words, IEnumerable<TopicOut> KnowledgeTopics);
public record Part2ImportOut(int Imported, int Skipped, IEnumerable<ImportError> Errors);

public static class ToeicPart2
{
  public const string Path = "/api/toeic/toeic-question-part2s";
  public static readonly ToeicPart Part = ToeicPart.Part2;

  public static ToeicContent Content(string? questionText, string? audio, string? explanation, IEnumerable<AnswerIn> answers, int[]? wordIds = null) =>
    new(null, null, null, ToeicHttp.ParseFile(audio), explanation, [], [new ToeicQuestionContent(questionText, null, ToeicHttp.Answers(answers), wordIds)]);

  public static Part2Detail Detail(ToeicItemDto d) =>
    new(d.Id, d.HasAudio, d.Questions[0].Text ?? string.Empty, d.Explanation, ToeicHttp.Tags(d.Tags), ToeicHttp.Answers(d.Questions[0]), ToeicHttp.Words(d.Questions[0]), ToeicHttp.Topics(d));
}

public class CreatePart2(IMediator m) : Endpoint<Part2Request, IResult>
{
  public override void Configure() { Post(ToeicPart2.Path); Tags("Toeic.Part2"); Summary(s => s.Summary = "Create a Part 2 (question-response) question"); }
  public override Task<IResult> ExecuteAsync(Part2Request r, CancellationToken ct) => ToeicHttp.Create(m, ToeicPart2.Part, ToeicPart2.Path, r.Input(), ct);
}

public class UpdatePart2(IMediator m) : Endpoint<Part2Request, IResult>
{
  public override void Configure() { Put(ToeicPart2.Path + "/{Id}"); Tags("Toeic.Part2"); Summary(s => s.Summary = "Update a Part 2 question"); }
  public override Task<IResult> ExecuteAsync(Part2Request r, CancellationToken ct) => ToeicHttp.Update(m, ToeicPart2.Part, r.Id, r.Input(), ct);
}

public class DeletePart2(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Delete(ToeicPart2.Path + "/{Id}"); Tags("Toeic.Part2"); Summary(s => s.Summary = "Delete a Part 2 question"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Delete(m, ToeicPart2.Part, r.Id, ct);
}

public class GetPart2(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Get(ToeicPart2.Path + "/{Id}"); Tags("Toeic.Part2"); Summary(s => s.Summary = "Get a Part 2 question with answers"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Get(m, ToeicPart2.Part, r.Id, ToeicPart2.Detail, ct);
}

public class ListPart2(IMediator m) : Endpoint<ToeicListRequest, IResult>
{
  public override void Configure() { Get(ToeicPart2.Path); Tags("Toeic.Part2"); Summary(s => s.Summary = "List Part 2 questions (search, tags = all of, paged)"); }
  public override Task<IResult> ExecuteAsync(ToeicListRequest r, CancellationToken ct) =>
    ToeicHttp.List(m, ToeicPart2.Part, r, s => new Part2Summary(s.Id, s.HasAudio, s.FirstQuestionText ?? string.Empty, s.Explanation, ToeicHttp.Tags(s.Tags)), ct);
}

public class ImportPart2(IMediator m) : Endpoint<Part2ImportRequest, IResult>
{
  public override void Configure() { Post(ToeicPart2.Path + "/import"); Tags("Toeic.Part2"); Summary(s => s.Summary = "Import Part 2 questions"); }
  public override Task<IResult> ExecuteAsync(Part2ImportRequest r, CancellationToken ct) => Run(m, r, ct);

  public static Task<IResult> Run(IMediator m, Part2ImportRequest r, CancellationToken ct) =>
    ToeicHttp.Import(m, ToeicPart2.Part,
      r.Questions.Select(q => new ToeicImportItem(ToeicPart2.Content(q.QuestionText, q.Audio, q.Explanation, q.Answers), q.Tags, q.QuestionText)).ToList(),
      r.SkipErrors, "Question", x => new Part2ImportOut(x.Imported, x.Skipped, x.Errors), ct);
}
