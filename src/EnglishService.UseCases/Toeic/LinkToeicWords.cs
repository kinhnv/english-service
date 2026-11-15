using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic;

/// <summary>The dictionary words of one question (by its item and position), replacing the ones it had.</summary>
public record ToeicWordLink(int ItemId, int OrderIndex, IReadOnlyList<int> WordIds);

/// <summary>Bulk "which words does this question practise", for items that already exist (e.g. after a JSON import).
/// All or nothing: an unknown item, position or word rejects the whole batch. Returns the number of questions set.</summary>
public record LinkToeicWordsCommand(ToeicPart Part, IReadOnlyList<ToeicWordLink> Links) : ICommand<Result<int>>;

public class LinkToeicWordsHandler(IRepository<ToeicItem> items, IReadRepository<DictionaryWord> words)
  : ICommandHandler<LinkToeicWordsCommand, Result<int>>
{
  public async ValueTask<Result<int>> Handle(LinkToeicWordsCommand command, CancellationToken ct)
  {
    foreach (var id in command.Links.SelectMany(l => l.WordIds).Distinct())
      if (id <= 0 || await words.GetByIdAsync(DictionaryWordId.From(id), ct) is null)
        return Invalid("WordIds", $"Dictionary word not found: {id}");

    var changed = new List<ToeicItem>();
    foreach (var group in command.Links.GroupBy(l => l.ItemId))
    {
      var item = await items.FirstOrDefaultAsync(new ToeicItemByIdSpec(command.Part, group.Key), ct);
      if (item is null) return Invalid("ItemId", $"Part {command.Part.Value} item not found: {group.Key}");
      var content = item.Content();
      var byIndex = group.ToDictionary(l => l.OrderIndex, l => l.WordIds);
      var bad = byIndex.Keys.Where(i => i < 0 || i >= content.Questions.Count).ToList();
      if (bad.Count > 0) return Invalid("OrderIndex", $"Item {group.Key} has no question at position {bad[0]}");
      var questions = content.Questions
        .Select((q, i) => byIndex.TryGetValue(i, out var ids) ? q with { WordIds = ids.ToList() } : q).ToList();
      var updated = item.Update(content with { Questions = questions });
      if (!updated.IsSuccess) return Result.Invalid(updated.ValidationErrors);
      changed.Add(item);
    }
    foreach (var item in changed) await items.UpdateAsync(item, ct);
    return command.Links.Count;
  }

  private static Result<int> Invalid(string field, string message) =>
    Result.Invalid(new ValidationError(field, message, null, ValidationSeverity.Error));
}
