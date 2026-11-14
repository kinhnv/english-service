using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Knowledge;

namespace EnglishService.UseCases.Toeic;

// ── read model (one shape for every part; the Web layer maps it to each part's JSON contract) ──

public record TagRefDto(int Id, string Name);
public record ToeicAnswerDto(int Id, int OrderIndex, string Text, bool IsCorrect);
public record WordRefDto(int Id, string Word, string WordType);
public record ToeicQuestionDto(int Id, int OrderIndex, string? Text, string? Explanation, IReadOnlyList<ToeicAnswerDto> Answers, IReadOnlyList<WordRefDto> Words);
public record ToeicPassageDto(int Id, int OrderIndex, string Type, string? Title, string Text);
public record ToeicItemDto(
  int Id, int Part, string? Title, string? Text, bool HasImage, bool HasAudio, string? Explanation,
  IReadOnlyList<TagRefDto> Tags, IReadOnlyList<KnowledgeTopicRefDto> KnowledgeTopics,
  IReadOnlyList<ToeicPassageDto> Passages, IReadOnlyList<ToeicQuestionDto> Questions);
public record ToeicItemSummaryDto(
  int Id, string? Title, string? Text, bool HasImage, bool HasAudio, string? Explanation,
  string? FirstQuestionText, string? FirstPassageTitle, int PassageCount, int QuestionCount, IReadOnlyList<TagRefDto> Tags);

public interface IToeicItemQueries
{
  /// <summary>The item's image or audio file, or null. The only query that reads file bytes.</summary>
  Task<ToeicFile?> GetFileAsync(ToeicPart part, int id, ToeicFileKind kind, CancellationToken ct);
  Task<ToeicItemDto?> GetAsync(ToeicPart part, int id, CancellationToken ct);
  Task<IReadOnlyList<ToeicItemDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
  /// <summary>Search matches the item's text fields and question texts; every given tag must be on the item.</summary>
  Task<PagedList<ToeicItemSummaryDto>> ListAsync(ToeicPart part, string? search, IReadOnlyCollection<int> tagIds, int page, int take, CancellationToken ct);
  Task<HashSet<string>> ExistingKeysAsync(ToeicPart part, IReadOnlyCollection<string> keys, CancellationToken ct);
}

public class ToeicItemByIdSpec : SingleResultSpecification<ToeicItem>
{
  public ToeicItemByIdSpec(ToeicPart part, int id)
  {
    Query.Where(i => i.Id == ToeicItemId.From(id) && i.Part == part)
      .Include(i => i.Passages)
      .Include(i => i.Questions).ThenInclude(q => q.Answers)
      .Include(i => i.Questions).ThenInclude(q => q.Words)
      .Include(i => i.Tags)
      .Include(i => i.KnowledgeLinks);
  }
}

// ── commands and queries ──

/// <summary>Content plus links. Tag, knowledge-topic and word ids must exist. Files never come back in responses, so on
/// update a content without image/audio keeps the stored file (audio is dropped only with <paramref name="RemoveAudio"/>).</summary>
public record ToeicItemInput(ToeicContent Content, IReadOnlyList<int> TagIds, IReadOnlyList<int> KnowledgeTopicIds, bool RemoveAudio = false);

public record CreateToeicItemCommand(ToeicPart Part, ToeicItemInput Input) : ICommand<Result<int>>;
public record UpdateToeicItemCommand(ToeicPart Part, int Id, ToeicItemInput Input) : ICommand<Result>;
public record DeleteToeicItemCommand(ToeicPart Part, int Id) : ICommand<Result>;
public record GetToeicItemQuery(ToeicPart Part, int Id) : IQuery<Result<ToeicItemDto>>;
public enum ToeicFileKind { Image, Audio }
public record GetToeicItemFileQuery(ToeicPart Part, int Id, ToeicFileKind Kind) : IQuery<Result<ToeicFile>>;
public record ListToeicItemsQuery(ToeicPart Part, string? Search, IReadOnlyList<int> TagIds, int Page, int Take) : IQuery<Result<PagedList<ToeicItemSummaryDto>>>;

public class ToeicItemHandlers(
  IRepository<ToeicItem> items,
  IReadRepository<Tag> tags,
  IReadRepository<KnowledgeTopic> topics,
  IReadRepository<DictionaryWord> words,
  IToeicItemQueries queries)
  : ICommandHandler<CreateToeicItemCommand, Result<int>>,
    ICommandHandler<UpdateToeicItemCommand, Result>,
    ICommandHandler<DeleteToeicItemCommand, Result>,
    IQueryHandler<GetToeicItemQuery, Result<ToeicItemDto>>,
    IQueryHandler<GetToeicItemFileQuery, Result<ToeicFile>>,
    IQueryHandler<ListToeicItemsQuery, Result<PagedList<ToeicItemSummaryDto>>>
{
  public async ValueTask<Result<int>> Handle(CreateToeicItemCommand command, CancellationToken ct)
  {
    var links = await CheckLinksAsync(command.Input, ct);
    if (links is not null) return Result.Invalid(links);
    var created = ToeicItem.Create(command.Part, command.Input.Content);
    if (!created.IsSuccess) return Result.Invalid(created.ValidationErrors);
    var item = created.Value;
    SetLinks(item, command.Input);
    await items.AddAsync(item, ct);
    return item.Id.Value;
  }

  public async ValueTask<Result> Handle(UpdateToeicItemCommand command, CancellationToken ct)
  {
    var item = await items.FirstOrDefaultAsync(new ToeicItemByIdSpec(command.Part, command.Id), ct);
    if (item is null) return Result.NotFound();
    var links = await CheckLinksAsync(command.Input, ct);
    if (links is not null) return Result.Invalid(links);
    var content = command.Input.Content;
    var stored = item.Content();
    if (content.Image is null) content = content with { Image = stored.Image };
    if (content.Audio is null && !command.Input.RemoveAudio) content = content with { Audio = stored.Audio };
    var updated = item.Update(content);
    if (!updated.IsSuccess) return updated;
    SetLinks(item, command.Input);
    await items.UpdateAsync(item, ct);
    return Result.Success();
  }

  public async ValueTask<Result> Handle(DeleteToeicItemCommand command, CancellationToken ct)
  {
    var item = await items.FirstOrDefaultAsync(new ToeicItemByIdSpec(command.Part, command.Id), ct);
    if (item is null) return Result.NotFound();
    await items.DeleteAsync(item, ct);
    return Result.Success();
  }

  public async ValueTask<Result<ToeicItemDto>> Handle(GetToeicItemQuery query, CancellationToken ct)
    => await queries.GetAsync(query.Part, query.Id, ct) is { } dto ? dto : Result.NotFound();

  public async ValueTask<Result<ToeicFile>> Handle(GetToeicItemFileQuery query, CancellationToken ct)
    => await queries.GetFileAsync(query.Part, query.Id, query.Kind, ct) is { } file ? file : Result.NotFound();

  public async ValueTask<Result<PagedList<ToeicItemSummaryDto>>> Handle(ListToeicItemsQuery query, CancellationToken ct)
    => await queries.ListAsync(query.Part, query.Search, query.TagIds, Math.Max(1, query.Page), Math.Clamp(query.Take, 1, 100), ct);

  private async Task<ValidationError?> CheckLinksAsync(ToeicItemInput input, CancellationToken ct)
  {
    foreach (var id in input.TagIds.Distinct())
      if (id <= 0 || await tags.GetByIdAsync(TagId.From(id), ct) is null)
        return new ValidationError("TagIds", $"Tag not found: {id}", null, ValidationSeverity.Error);
    foreach (var id in input.KnowledgeTopicIds.Distinct())
      if (id <= 0 || await topics.GetByIdAsync(KnowledgeTopicId.From(id), ct) is null)
        return new ValidationError("KnowledgeTopicIds", $"KnowledgeTopic not found: {id}", null, ValidationSeverity.Error);
    foreach (var id in input.Content.Questions.SelectMany(q => q.WordIds ?? []).Distinct())
      if (id <= 0 || await words.GetByIdAsync(DictionaryWordId.From(id), ct) is null)
        return new ValidationError("WordIds", $"Dictionary word not found: {id}", null, ValidationSeverity.Error);
    return null;
  }

  private static void SetLinks(ToeicItem item, ToeicItemInput input)
  {
    item.SetTags(input.TagIds.Select(TagId.From));
    item.SetKnowledgeTopics(input.KnowledgeTopicIds.Select(KnowledgeTopicId.From));
  }
}
