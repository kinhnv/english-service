using IResult = Microsoft.AspNetCore.Http.IResult;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Web.Toeic;

// Shared JSON pieces of the per-part contracts (property order = JSON order).
public record TagOut(int Id, string Name);
public record TopicOut(int Id, string Title);
public record AnswerOut(int Id, string Text, bool IsCorrect);
public record AnswerIn(string Text, bool IsCorrect);
public record CreatedOut(int Id);
public record PageOut<T>(IEnumerable<T> Items, int TotalCount);

public class ToeicListRequest
{
  public string? Search { get; set; }
  public int[] Tags { get; set; } = [];
  public int Page { get; set; } = 1;
  public int Take { get; set; } = 20;
}

public class ToeicIdRequest
{
  public int Id { get; set; }
}

/// <summary>
/// The seven TOEIC resources (/api/toeic/toeic-*s) keep their routes and JSON; they all run the same commands on the one
/// ToeicItem model. Each part file only maps its request to <see cref="ToeicContent"/> and the result to its JSON.
/// </summary>
public static class ToeicHttp
{
  public static IEnumerable<TagOut> Tags(IEnumerable<TagRefDto> tags) => tags.Select(t => new TagOut(t.Id, t.Name));
  public static IEnumerable<TopicOut> Topics(ToeicItemDto d) => d.KnowledgeTopics.Select(t => new TopicOut(t.Id, t.Title));
  public static IEnumerable<AnswerOut> Answers(ToeicQuestionDto q) => q.Answers.Select(a => new AnswerOut(a.Id, a.Text, a.IsCorrect));
  public static IReadOnlyList<ToeicAnswerContent> Answers(IEnumerable<AnswerIn>? answers) =>
    (answers ?? []).Select(a => new ToeicAnswerContent(a.Text ?? string.Empty, a.IsCorrect)).ToList();
  public static string Preview(string? text) => text is null ? string.Empty : text.Length > 100 ? text[..100] + "..." : text;

  public static IResult Problem(Ardalis.Result.IResult result) => result.Status switch
  {
    ResultStatus.NotFound => TypedResults.NotFound(),
    ResultStatus.Invalid => TypedResults.ValidationProblem(result.ValidationErrors
      .GroupBy(e => e.Identifier ?? string.Empty)
      .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),
    ResultStatus.Conflict => TypedResults.Problem(detail: string.Join("; ", result.Errors), statusCode: StatusCodes.Status409Conflict),
    _ => TypedResults.Problem(detail: string.Join("; ", result.Errors), statusCode: StatusCodes.Status400BadRequest),
  };

  public static async Task<IResult> Create(IMediator mediator, ToeicPart part, string path, ToeicItemInput input, CancellationToken ct)
  {
    var r = await mediator.Send(new CreateToeicItemCommand(part, input), ct);
    return r.IsSuccess ? TypedResults.Created($"{path}/{r.Value}", new CreatedOut(r.Value)) : Problem(r);
  }

  /// <param name="noContent">Part 5 answered 204, the others 200 with an empty object.</param>
  public static async Task<IResult> Update(IMediator mediator, ToeicPart part, int id, ToeicItemInput input, CancellationToken ct, bool noContent = false)
  {
    var r = await mediator.Send(new UpdateToeicItemCommand(part, id, input), ct);
    if (!r.IsSuccess) return Problem(r);
    return noContent ? TypedResults.NoContent() : TypedResults.Ok(new { });
  }

  public static async Task<IResult> Delete(IMediator mediator, ToeicPart part, int id, CancellationToken ct)
  {
    var r = await mediator.Send(new DeleteToeicItemCommand(part, id), ct);
    return r.IsSuccess ? TypedResults.NoContent() : Problem(r);
  }

  public static async Task<IResult> Get<T>(IMediator mediator, ToeicPart part, int id, Func<ToeicItemDto, T> map, CancellationToken ct)
  {
    var r = await mediator.Send(new GetToeicItemQuery(part, id), ct);
    return r.IsSuccess ? TypedResults.Ok(map(r.Value)) : Problem(r);
  }

  public static async Task<IResult> List<T>(IMediator mediator, ToeicPart part, ToeicListRequest req, Func<ToeicItemSummaryDto, T> map, CancellationToken ct)
  {
    var r = await mediator.Send(new ListToeicItemsQuery(part, req.Search, req.Tags, req.Page, req.Take), ct);
    return r.IsSuccess ? TypedResults.Ok(new PageOut<T>(r.Value.Items.Select(map), r.Value.TotalCount)) : Problem(r);
  }

  /// <summary>200 with the report, or 422 with the same shape when errors stopped the import (SkipErrors false).</summary>
  public static async Task<IResult> Import(IMediator mediator, ToeicPart part, IReadOnlyList<ToeicImportItem> items, bool skipErrors,
    string noun, Func<ToeicImportResult, object> shape, CancellationToken ct)
  {
    var r = await mediator.Send(new ImportToeicItemsCommand(part, items, skipErrors, noun), ct);
    if (r.IsSuccess) return TypedResults.Ok(shape(r.Value));
    if (r.Status != ResultStatus.Invalid) return Problem(r);
    var errors = r.ValidationErrors.Select(e => new ImportError(int.Parse(e.Identifier), e.ErrorCode ?? string.Empty, e.ErrorMessage)).ToList();
    return TypedResults.UnprocessableEntity(shape(new ToeicImportResult(0, items.Count, errors, [])));
  }
}

/// <summary>A question in a request (parts 3, 4, 6, 7). Questions are stored in OrderIndex order (positions 0..n-1).</summary>
public class QuestionIn
{
  public int OrderIndex { get; set; }
  public string? QuestionText { get; set; }
  public string? Explanation { get; set; }
  public List<AnswerIn> Answers { get; set; } = [];

  public static IReadOnlyList<ToeicQuestionContent> Content(IEnumerable<QuestionIn>? questions) =>
    (questions ?? []).Select((q, i) => (q, i)).OrderBy(x => x.q.OrderIndex).ThenBy(x => x.i)
      .Select(x => new ToeicQuestionContent(x.q.QuestionText, x.q.Explanation, ToeicHttp.Answers(x.q.Answers))).ToList();
}

public record QuestionOut(int Id, int OrderIndex, string QuestionText, string? Explanation, IEnumerable<AnswerOut> Answers)
{
  public static IEnumerable<QuestionOut> From(ToeicItemDto d) =>
    d.Questions.Select(q => new QuestionOut(q.Id, q.OrderIndex, q.Text ?? string.Empty, q.Explanation, ToeicHttp.Answers(q)));
}
