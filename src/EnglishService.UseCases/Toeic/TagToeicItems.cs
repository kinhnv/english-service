using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic;

/// <summary>The tags of one existing item, replacing the ones it had.</summary>
public record ToeicItemTags(int ItemId, IReadOnlyList<int> TagIds);

/// <summary>Bulk re-tag existing items of a part (e.g. topic tags after a JSON import). All or nothing: an unknown item
/// or tag rejects the whole batch. Returns the number of items set.</summary>
public record TagToeicItemsCommand(ToeicPart Part, IReadOnlyList<ToeicItemTags> Items) : ICommand<Result<int>>;

public class TagToeicItemsHandler(IRepository<ToeicItem> items, IReadRepository<Tag> tags)
  : ICommandHandler<TagToeicItemsCommand, Result<int>>
{
  public async ValueTask<Result<int>> Handle(TagToeicItemsCommand command, CancellationToken ct)
  {
    foreach (var id in command.Items.SelectMany(i => i.TagIds).Distinct())
      if (id <= 0 || await tags.GetByIdAsync(TagId.From(id), ct) is null)
        return Invalid("TagIds", $"Tag not found: {id}");

    var changed = new List<ToeicItem>();
    foreach (var entry in command.Items)
    {
      var item = await items.FirstOrDefaultAsync(new ToeicItemByIdSpec(command.Part, entry.ItemId), ct);
      if (item is null) return Invalid("ItemId", $"Part {command.Part.Value} item not found: {entry.ItemId}");
      item.SetTags(entry.TagIds.Distinct().Select(TagId.From));
      changed.Add(item);
    }
    foreach (var item in changed) await items.UpdateAsync(item, ct);
    return changed.Count;
  }

  private static Result<int> Invalid(string field, string message) =>
    Result.Invalid(new ValidationError(field, message, null, ValidationSeverity.Error));
}
