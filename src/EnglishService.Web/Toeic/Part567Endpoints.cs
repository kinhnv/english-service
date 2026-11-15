using IResult = Microsoft.AspNetCore.Http.IResult;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Web.Toeic;

// ── Part 5 — Incomplete sentences: one sentence, 4 answers ──

public class Part5Request
{
  public int Id { get; set; }
  public string Text { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public int[] TagIds { get; set; } = [];
  public int[] KnowledgeTopicIds { get; set; } = [];
  public int[] WordIds { get; set; } = [];
  public List<AnswerIn> Answers { get; set; } = [];

  public ToeicItemInput Input() => new(ToeicPart5.Content(Text, Explanation, Answers, WordIds), TagIds, KnowledgeTopicIds);
}

public class Part5ImportItem
{
  public string Text { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public string[] Tags { get; set; } = [];
  public List<AnswerIn> Answers { get; set; } = [];
}

public class Part5ImportRequest
{
  public bool SkipErrors { get; set; }
  public List<Part5ImportItem> Questions { get; set; } = [];
}

public record Part5Summary(int Id, string Text, IEnumerable<TagOut> Tags, bool HasExplanation);
public record Part5Detail(int Id, string Text, string? Explanation, IEnumerable<TagOut> Tags, IEnumerable<AnswerOut> Answers, IEnumerable<WordOut> Words, IEnumerable<TopicOut> KnowledgeTopics);
public record Part5ImportedAnswer(string Text, bool IsCorrect);
public record Part5Imported(int Id, string Text, string? Explanation, IEnumerable<string> Tags, IEnumerable<Part5ImportedAnswer> Answers);
public record Part5ImportOut(int Imported, int Skipped, IEnumerable<ImportError> Errors, IEnumerable<Part5Imported> ImportedQuestions);

public static class ToeicPart5
{
  public const string Path = "/api/toeic/toeic-question-part5s";
  public static readonly ToeicPart Part = ToeicPart.Part5;

  public static ToeicContent Content(string? text, string? explanation, IEnumerable<AnswerIn> answers, int[]? wordIds = null) =>
    new(null, null, null, null, explanation, [], [new ToeicQuestionContent(text, null, ToeicHttp.Answers(answers), wordIds)]);

  public static Part5Detail Detail(ToeicItemDto d) =>
    new(d.Id, d.Questions[0].Text ?? string.Empty, d.Explanation, ToeicHttp.Tags(d.Tags), ToeicHttp.Answers(d.Questions[0]), ToeicHttp.Words(d.Questions[0]), ToeicHttp.Topics(d));

  public static Part5Imported Imported(ToeicItemDto d) =>
    new(d.Id, d.Questions[0].Text ?? string.Empty, d.Explanation, d.Tags.Select(t => t.Name), d.Questions[0].Answers.Select(a => new Part5ImportedAnswer(a.Text, a.IsCorrect)));
}

public class CreatePart5(IMediator m) : Endpoint<Part5Request, IResult>
{
  public override void Configure() { Post(ToeicPart5.Path); Tags("Toeic.Part5"); Summary(s => s.Summary = "Create a Part 5 (incomplete sentence) question"); }
  public override Task<IResult> ExecuteAsync(Part5Request r, CancellationToken ct) => ToeicHttp.Create(m, ToeicPart5.Part, ToeicPart5.Path, r.Input(), ct);
}

public class UpdatePart5(IMediator m) : Endpoint<Part5Request, IResult>
{
  public override void Configure() { Put(ToeicPart5.Path + "/{Id}"); Tags("Toeic.Part5"); Summary(s => s.Summary = "Update a Part 5 question"); }
  public override Task<IResult> ExecuteAsync(Part5Request r, CancellationToken ct) => ToeicHttp.Update(m, ToeicPart5.Part, r.Id, r.Input(), ct, noContent: true);
}

public class DeletePart5(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Delete(ToeicPart5.Path + "/{Id}"); Tags("Toeic.Part5"); Summary(s => s.Summary = "Delete a Part 5 question"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Delete(m, ToeicPart5.Part, r.Id, ct);
}

public class GetPart5(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Get(ToeicPart5.Path + "/{Id}"); Tags("Toeic.Part5"); Summary(s => s.Summary = "Get a Part 5 question with answers"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Get(m, ToeicPart5.Part, r.Id, ToeicPart5.Detail, ct);
}

public class ListPart5(IMediator m) : Endpoint<ToeicListRequest, IResult>
{
  public override void Configure() { Get(ToeicPart5.Path); Tags("Toeic.Part5"); Summary(s => s.Summary = "List Part 5 questions (search, tags = all of, paged)"); }
  public override Task<IResult> ExecuteAsync(ToeicListRequest r, CancellationToken ct) =>
    ToeicHttp.List(m, ToeicPart5.Part, r, s => new Part5Summary(s.Id, s.FirstQuestionText ?? string.Empty, ToeicHttp.Tags(s.Tags), s.Explanation is not null), ct);
}

public class ImportPart5(IMediator m) : Endpoint<Part5ImportRequest, IResult>
{
  public override void Configure() { Post(ToeicPart5.Path + "/import"); Tags("Toeic.Part5"); Summary(s => s.Summary = "Import Part 5 questions"); }
  public override Task<IResult> ExecuteAsync(Part5ImportRequest r, CancellationToken ct) => Run(m, r, ct);

  public static Task<IResult> Run(IMediator m, Part5ImportRequest r, CancellationToken ct) =>
    ToeicHttp.Import(m, ToeicPart5.Part,
      r.Questions.Select(q => new ToeicImportItem(ToeicPart5.Content(q.Text, q.Explanation, q.Answers), q.Tags, q.Text)).ToList(),
      r.SkipErrors, "Question", x => new Part5ImportOut(x.Imported, x.Skipped, x.Errors, x.ImportedItems.Select(ToeicPart5.Imported)), ct);
}

// ── Part 6 — Text completion: passage with 4 "_____" blanks (3 in pre-2016 books), one question per blank (no question text) ──

public class Part6Request
{
  public int Id { get; set; }
  public string? PassageTitle { get; set; }
  public string PassageText { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public int[] TagIds { get; set; } = [];
  public int[] KnowledgeTopicIds { get; set; } = [];
  public List<QuestionIn> Questions { get; set; } = [];

  public ToeicItemInput Input() => new(ToeicPart6.Content(PassageTitle, PassageText, Explanation, Questions), TagIds, KnowledgeTopicIds);
}

public class Part6ImportItem
{
  public string? PassageTitle { get; set; }
  public string PassageText { get; set; } = string.Empty;
  public string? Explanation { get; set; }
  public string[] Tags { get; set; } = [];
  public List<QuestionIn> Questions { get; set; } = [];
}

public class Part6ImportRequest
{
  public bool SkipErrors { get; set; }
  public List<Part6ImportItem> Passages { get; set; } = [];
}

public record Part6Question(int Id, int OrderIndex, string? Explanation, IEnumerable<AnswerOut> Answers, IEnumerable<WordOut> Words);
public record Part6Summary(int Id, string? PassageTitle, string PassageTextPreview, IEnumerable<TagOut> Tags, int QuestionCount);
public record Part6Detail(int Id, string? PassageTitle, string PassageText, string? Explanation, IEnumerable<TagOut> Tags, IEnumerable<Part6Question> Questions, IEnumerable<TopicOut> KnowledgeTopics);
public record Part6ImportOut(int Imported, int Skipped, IEnumerable<ImportError> Errors, IEnumerable<Part6Detail> ImportedPassages);

public static class ToeicPart6
{
  public const string Path = "/api/toeic/toeic-passage-part6s";
  public static readonly ToeicPart Part = ToeicPart.Part6;

  public static ToeicContent Content(string? title, string? text, string? explanation, IEnumerable<QuestionIn> questions) =>
    new(title, text, null, null, explanation, [], QuestionIn.Content(questions));

  public static Part6Detail Detail(ToeicItemDto d) =>
    new(d.Id, d.Title, d.Text ?? string.Empty, d.Explanation, ToeicHttp.Tags(d.Tags),
      d.Questions.Select(q => new Part6Question(q.Id, q.OrderIndex, q.Explanation, ToeicHttp.Answers(q), ToeicHttp.Words(q))), ToeicHttp.Topics(d));
}

public class CreatePart6(IMediator m) : Endpoint<Part6Request, IResult>
{
  public override void Configure() { Post(ToeicPart6.Path); Tags("Toeic.Part6"); Summary(s => s.Summary = "Create a Part 6 passage (3–4 blanks) with one question per blank"); }
  public override Task<IResult> ExecuteAsync(Part6Request r, CancellationToken ct) => ToeicHttp.Create(m, ToeicPart6.Part, ToeicPart6.Path, r.Input(), ct);
}

public class UpdatePart6(IMediator m) : Endpoint<Part6Request, IResult>
{
  public override void Configure() { Put(ToeicPart6.Path + "/{Id}"); Tags("Toeic.Part6"); Summary(s => s.Summary = "Update a Part 6 passage"); }
  public override Task<IResult> ExecuteAsync(Part6Request r, CancellationToken ct) => ToeicHttp.Update(m, ToeicPart6.Part, r.Id, r.Input(), ct);
}

public class DeletePart6(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Delete(ToeicPart6.Path + "/{Id}"); Tags("Toeic.Part6"); Summary(s => s.Summary = "Delete a Part 6 passage"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Delete(m, ToeicPart6.Part, r.Id, ct);
}

public class GetPart6(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Get(ToeicPart6.Path + "/{Id}"); Tags("Toeic.Part6"); Summary(s => s.Summary = "Get a Part 6 passage with questions and answers"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Get(m, ToeicPart6.Part, r.Id, ToeicPart6.Detail, ct);
}

public class ListPart6(IMediator m) : Endpoint<ToeicListRequest, IResult>
{
  public override void Configure() { Get(ToeicPart6.Path); Tags("Toeic.Part6"); Summary(s => s.Summary = "List Part 6 passages (search, tags = all of, paged)"); }
  public override Task<IResult> ExecuteAsync(ToeicListRequest r, CancellationToken ct) =>
    ToeicHttp.List(m, ToeicPart6.Part, r, s => new Part6Summary(s.Id, s.Title, ToeicHttp.Preview(s.Text), ToeicHttp.Tags(s.Tags), s.QuestionCount), ct);
}

public class ImportPart6(IMediator m) : Endpoint<Part6ImportRequest, IResult>
{
  public override void Configure() { Post(ToeicPart6.Path + "/import"); Tags("Toeic.Part6"); Summary(s => s.Summary = "Import Part 6 passages"); }
  public override Task<IResult> ExecuteAsync(Part6ImportRequest r, CancellationToken ct) => Run(m, r, ct);

  public static Task<IResult> Run(IMediator m, Part6ImportRequest r, CancellationToken ct) =>
    ToeicHttp.Import(m, ToeicPart6.Part,
      r.Passages.Select(p => new ToeicImportItem(ToeicPart6.Content(p.PassageTitle, p.PassageText, p.Explanation, p.Questions), p.Tags, p.PassageTitle ?? string.Empty)).ToList(),
      r.SkipErrors, "Passage", x => new Part6ImportOut(x.Imported, x.Skipped, x.Errors, x.ImportedItems.Select(ToeicPart6.Detail)), ct);
}

// ── Part 7 — Reading: 1–3 passages, 2–5 questions (single; 5 only in pre-2016 books) or 5 (double/triple) ──

public class PassageIn
{
  public int OrderIndex { get; set; }
  public string PassageType { get; set; } = string.Empty;
  public string? PassageTitle { get; set; }
  public string PassageText { get; set; } = string.Empty;
}

public class Part7Request
{
  public int Id { get; set; }
  public int PassageCount { get; set; }
  public string? Explanation { get; set; }
  public int[] TagIds { get; set; } = [];
  public int[] KnowledgeTopicIds { get; set; } = [];
  public List<PassageIn> Passages { get; set; } = [];
  public List<QuestionIn> Questions { get; set; } = [];
}

public class Part7ImportItem
{
  public string? Explanation { get; set; }
  public string[] Tags { get; set; } = [];
  public List<PassageIn> Passages { get; set; } = [];
  public List<QuestionIn> Questions { get; set; } = [];
}

public class Part7ImportRequest
{
  public bool SkipErrors { get; set; }
  public List<Part7ImportItem> Sets { get; set; } = [];
}

public record Part7Passage(int Id, int OrderIndex, string PassageType, string? PassageTitle, string PassageText);
public record Part7Summary(int Id, int PassageCount, string? FirstPassageTitle, IEnumerable<TagOut> Tags, int QuestionCount);
public record Part7Detail(int Id, int PassageCount, string? Explanation, IEnumerable<TagOut> Tags, IEnumerable<Part7Passage> Passages, IEnumerable<QuestionOut> Questions, IEnumerable<TopicOut> KnowledgeTopics);
public record Part7ImportOut(int Imported, int Skipped, IEnumerable<ImportError> Errors, IEnumerable<Part7Detail> ImportedSets);

public static class ToeicPart7
{
  public const string Path = "/api/toeic/toeic-passage-set-part7s";
  public static readonly ToeicPart Part = ToeicPart.Part7;

  /// <summary>Content, or the first unknown passage type (accepted: a type name like "Email", or its number).</summary>
  public static (ToeicContent? Content, string? Error) Content(string? explanation, IEnumerable<PassageIn> passages, IEnumerable<QuestionIn> questions)
  {
    var parsed = new List<ToeicPassageContent>();
    foreach (var p in passages.Select((p, i) => (p, i)).OrderBy(x => x.p.OrderIndex).ThenBy(x => x.i).Select(x => x.p))
    {
      if (PassagePart7Type.TryFromName(p.PassageType, true, out var t) ||
          (int.TryParse(p.PassageType, out var v) && PassagePart7Type.TryFromValue(v, out t)))
        parsed.Add(new ToeicPassageContent(t, p.PassageTitle, p.PassageText ?? string.Empty));
      else return (null, $"Unrecognized PassageType: {p.PassageType}");
    }
    return (new ToeicContent(null, null, null, null, explanation, parsed, QuestionIn.Content(questions)), null);
  }

  public static Part7Detail Detail(ToeicItemDto d) =>
    new(d.Id, d.Passages.Count, d.Explanation, ToeicHttp.Tags(d.Tags),
      d.Passages.Select(p => new Part7Passage(p.Id, p.OrderIndex, p.Type, p.Title, p.Text)), QuestionOut.From(d), ToeicHttp.Topics(d));

  public static IResult BadType(string error) =>
    TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["Passages"] = [error] });
}

public class CreatePart7(IMediator m) : Endpoint<Part7Request, IResult>
{
  public override void Configure() { Post(ToeicPart7.Path); Tags("Toeic.Part7"); Summary(s => s.Summary = "Create a Part 7 passage set (1–3 passages) with its questions"); }
  public override async Task<IResult> ExecuteAsync(Part7Request r, CancellationToken ct)
  {
    var (content, error) = ToeicPart7.Content(r.Explanation, r.Passages, r.Questions);
    return content is null ? ToeicPart7.BadType(error!) : await ToeicHttp.Create(m, ToeicPart7.Part, ToeicPart7.Path, new(content, r.TagIds, r.KnowledgeTopicIds), ct);
  }
}

public class UpdatePart7(IMediator m) : Endpoint<Part7Request, IResult>
{
  public override void Configure() { Put(ToeicPart7.Path + "/{Id}"); Tags("Toeic.Part7"); Summary(s => s.Summary = "Update a Part 7 passage set"); }
  public override async Task<IResult> ExecuteAsync(Part7Request r, CancellationToken ct)
  {
    var (content, error) = ToeicPart7.Content(r.Explanation, r.Passages, r.Questions);
    return content is null ? ToeicPart7.BadType(error!) : await ToeicHttp.Update(m, ToeicPart7.Part, r.Id, new(content, r.TagIds, r.KnowledgeTopicIds), ct);
  }
}

public class DeletePart7(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Delete(ToeicPart7.Path + "/{Id}"); Tags("Toeic.Part7"); Summary(s => s.Summary = "Delete a Part 7 passage set"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Delete(m, ToeicPart7.Part, r.Id, ct);
}

public class GetPart7(IMediator m) : Endpoint<ToeicIdRequest, IResult>
{
  public override void Configure() { Get(ToeicPart7.Path + "/{Id}"); Tags("Toeic.Part7"); Summary(s => s.Summary = "Get a Part 7 passage set with passages, questions and answers"); }
  public override Task<IResult> ExecuteAsync(ToeicIdRequest r, CancellationToken ct) => ToeicHttp.Get(m, ToeicPart7.Part, r.Id, ToeicPart7.Detail, ct);
}

public class ListPart7(IMediator m) : Endpoint<ToeicListRequest, IResult>
{
  public override void Configure() { Get(ToeicPart7.Path); Tags("Toeic.Part7"); Summary(s => s.Summary = "List Part 7 passage sets (search, tags = all of, paged)"); }
  public override Task<IResult> ExecuteAsync(ToeicListRequest r, CancellationToken ct) =>
    ToeicHttp.List(m, ToeicPart7.Part, r, s => new Part7Summary(s.Id, s.PassageCount, s.FirstPassageTitle, ToeicHttp.Tags(s.Tags), s.QuestionCount), ct);
}

public class ImportPart7(IMediator m) : Endpoint<Part7ImportRequest, IResult>
{
  public override void Configure() { Post(ToeicPart7.Path + "/import"); Tags("Toeic.Part7"); Summary(s => s.Summary = "Import Part 7 passage sets"); }
  public override Task<IResult> ExecuteAsync(Part7ImportRequest r, CancellationToken ct) => Run(m, r, ct);

  public static Task<IResult> Run(IMediator m, Part7ImportRequest r, CancellationToken ct) =>
    ToeicHttp.Import(m, ToeicPart7.Part,
      r.Sets.Select(set =>
      {
        var (content, error) = ToeicPart7.Content(set.Explanation, set.Passages, set.Questions);
        var label = set.Passages.OrderBy(p => p.OrderIndex).FirstOrDefault()?.PassageTitle ?? string.Empty;
        return new ToeicImportItem(content ?? new ToeicContent(null, null, null, null, null, [], []), set.Tags, label, error);
      }).ToList(),
      r.SkipErrors, "Passage set", x => new Part7ImportOut(x.Imported, x.Skipped, x.Errors, x.ImportedItems.Select(ToeicPart7.Detail)), ct);
}
