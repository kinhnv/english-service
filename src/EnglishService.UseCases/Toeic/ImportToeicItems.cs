using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.EnglishAggregate.Specifications;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic;

public record ImportError(int Index, string Text, string Reason);

/// <param name="Label">Shown in errors to identify the item (e.g. its text).</param>
/// <param name="TagNames">Tags by name; missing tags are created.</param>
/// <param name="PreError">A problem the caller found while reading the item (e.g. an unknown passage type).</param>
public record ToeicImportItem(ToeicContent Content, IReadOnlyList<string> TagNames, string Label, string? PreError = null);

/// <param name="Noun">How the part calls an item in duplicate errors ("Question", "Conversation", …).</param>
public record ImportToeicItemsCommand(ToeicPart Part, IReadOnlyList<ToeicImportItem> Items, bool SkipErrors, string Noun)
  : ICommand<Result<ToeicImportResult>>;

/// <summary><see cref="ImportedItems"/> are the created items (empty when nothing was imported).</summary>
public record ToeicImportResult(int Imported, int Skipped, IReadOnlyList<ImportError> Errors, IReadOnlyList<ToeicItemDto> ImportedItems);

/// <summary>
/// Validates every item with the part rules, then skips duplicates (same idempotency key in the database or earlier in
/// the batch). Errors list invalid items first, then duplicates. Without SkipErrors any error imports nothing
/// (Result.Invalid carrying the report — the endpoint answers 422).
/// </summary>
public class ImportToeicItemsHandler(IRepository<ToeicItem> items, IRepository<Tag> tags, IToeicItemQueries queries)
  : ICommandHandler<ImportToeicItemsCommand, Result<ToeicImportResult>>
{
  public async ValueTask<Result<ToeicImportResult>> Handle(ImportToeicItemsCommand command, CancellationToken ct)
  {
    var errors = new List<ImportError>();
    var valid = new List<(int Index, ToeicImportItem Source, ToeicItem Item)>();
    for (var i = 0; i < command.Items.Count; i++)
    {
      var source = command.Items[i];
      if (source.PreError is not null)
      {
        errors.Add(new ImportError(i, source.Label, source.PreError));
        continue;
      }
      var created = ToeicItem.Create(command.Part, source.Content);
      if (created.IsSuccess) valid.Add((i, source, created.Value));
      else errors.Add(new ImportError(i, source.Label, string.Join("; ", created.ValidationErrors.Select(e => e.ErrorMessage))));
    }

    var existing = await queries.ExistingKeysAsync(command.Part, valid.Select(v => v.Item.IdempotencyKey).ToList(), ct);
    var toAdd = new List<(ToeicImportItem Source, ToeicItem Item)>();
    foreach (var (index, source, item) in valid)
    {
      if (!existing.Add(item.IdempotencyKey))
        errors.Add(new ImportError(index, source.Label, $"{command.Noun} already exists in database"));
      else toAdd.Add((source, item));
    }

    if (errors.Count > 0 && !command.SkipErrors)
      return Result.Invalid(errors.Select(e => new ValidationError(e.Index.ToString(), e.Reason, e.Text, ValidationSeverity.Error)));

    var tagIds = await ResolveTagsAsync(toAdd.SelectMany(a => a.Source.TagNames), ct);
    foreach (var (source, item) in toAdd)
    {
      item.SetTags(source.TagNames.Select(n => n.Trim()).Where(n => n.Length > 0).Select(n => tagIds[n]));
      await items.AddAsync(item, ct);
    }

    var imported = toAdd.Count == 0 ? [] : await queries.GetManyAsync(toAdd.Select(a => a.Item.Id.Value).ToList(), ct);
    return new ToeicImportResult(toAdd.Count, command.Items.Count - toAdd.Count, errors, imported);
  }

  /// <summary>Tag name (as given, trimmed) → id; names are matched case-insensitively and created when missing.</summary>
  private async Task<Dictionary<string, TagId>> ResolveTagsAsync(IEnumerable<string> names, CancellationToken ct)
  {
    var map = new Dictionary<string, TagId>(StringComparer.OrdinalIgnoreCase);
    foreach (var name in names.Select(n => n.Trim()).Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
    {
      var tag = await tags.FirstOrDefaultAsync(new TagByNameSpec(name), ct) ?? await tags.AddAsync(new Tag(name), ct);
      map[name] = tag.Id;
    }
    return map;
  }
}
