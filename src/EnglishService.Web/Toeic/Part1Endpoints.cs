using IResult = Microsoft.AspNetCore.Http.IResult;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Web.Toeic;

// Part 1 — Photographs: image (+ audio), one question with 4 answers.

public class Part1Request
{
  public int Id { get; set; }
  public string ImageUrl { get; set; } = string.Empty;
  public string? AudioUrl { get; set; }
  public string? Explanation { get; set; }
  public int[] TagIds { get; set; } = [];
  public int[] KnowledgeTopicIds { get; set; } = [];
  public List<AnswerIn> Answers { get; set; } = [];

  public ToeicContent Content() => ToeicPart1.Content(ImageUrl, AudioUrl, Explanation, Answers);
  public ToeicItemInput Input() => new(Content(), TagIds, KnowledgeTopicIds);
}

public class Part1ImportItem
{
  public string ImageUrl { get; set; } = string.Empty;
  public string? AudioUrl { get; set; }
  public string? Explanation { get; set; }
  public string[] Tags { get; set; } = [];
  public List<AnswerIn> Answers { get; set; } = [];
}

public class Part1ImportRequest
{
  public bool SkipErrors { get; set; }
  public List<Part1ImportItem> Questions { get; set; } = [];
}

public record Part1Summary(int Id, string? ImageUrl, string? AudioUrl, string? Explanation, IEnumerable<TagOut> Tags);
public record Part1Detail(int Id, string? ImageUrl, string? AudioUrl, string? Explanation, IEnumerable<TagOut> Tags, IEnumerable<AnswerOut> Answers, IEnumerable<TopicOut> KnowledgeTopics);
public record Part1ImportOut(int Imported, int Skipped, IEnumerable<ImportError> Errors);

public static class ToeicPart1
{
  public const string Path = "/api/toeic/toeic-question-part1s";
  public static readonly ToeicPart Part = ToeicPart.Part1;

  public static ToeicContent Content(string? imageUrl, string? audioUrl, string? explanation, IEnumerable<AnswerIn> answers) =>
    new(null, null, imageUrl, audioUrl, explanation, [], [new ToeicQuestionContent(null, null, ToeicHttp.Answers(answers))]);

  public static Part1Detail Detail(ToeicItemDto d) =>
    new(d.Id, d.ImageUrl, d.AudioUrl, d.Explanation, ToeicHttp.Tags(d.Tags), ToeicHttp.Answers(d.Questions[0]), ToeicHttp.Topics(d));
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
    ToeicHttp.List(m, ToeicPart1.Part, r, s => new Part1Summary(s.Id, s.ImageUrl, s.AudioUrl, s.Explanation, ToeicHttp.Tags(s.Tags)), ct);
}

public class ImportPart1(IMediator m) : Endpoint<Part1ImportRequest, IResult>
{
  public override void Configure() { Post(ToeicPart1.Path + "/import"); Tags("Toeic.Part1"); Summary(s => s.Summary = "Import Part 1 questions"); }
  public override Task<IResult> ExecuteAsync(Part1ImportRequest r, CancellationToken ct) =>
    ToeicHttp.Import(m, ToeicPart1.Part,
      r.Questions.Select(q => new ToeicImportItem(ToeicPart1.Content(q.ImageUrl, q.AudioUrl, q.Explanation, q.Answers), q.Tags, $"{q.ImageUrl} / {q.AudioUrl}")).ToList(),
      r.SkipErrors, "Question", x => new Part1ImportOut(x.Imported, x.Skipped, x.Errors), ct);
}
