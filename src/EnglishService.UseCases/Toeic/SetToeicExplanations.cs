using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic;

/// <summary>An explanation of an existing item: <paramref name="OrderIndex"/> null = the item's own explanation (parts 1, 2,
/// 5 keep theirs there), else the question at that position. Null/blank text clears it.</summary>
public record ToeicExplanation(int ItemId, int? OrderIndex, string? Text);

/// <summary>Bulk "why is this the answer", for items that already exist (an import skips existing items). Only the listed
/// explanations change. All or nothing: an unknown item or position rejects the whole batch. Returns the number set.</summary>
public record SetToeicExplanationsCommand(ToeicPart Part, IReadOnlyList<ToeicExplanation> Explanations) : ICommand<Result<int>>;

public class SetToeicExplanationsHandler(IRepository<ToeicItem> items) : ICommandHandler<SetToeicExplanationsCommand, Result<int>>
{
  public async ValueTask<Result<int>> Handle(SetToeicExplanationsCommand command, CancellationToken ct)
  {
    var changed = new List<ToeicItem>();
    foreach (var group in command.Explanations.GroupBy(e => e.ItemId))
    {
      var item = await items.FirstOrDefaultAsync(new ToeicItemByIdSpec(command.Part, group.Key), ct);
      if (item is null) return Invalid("ItemId", $"Part {command.Part.Value} item not found: {group.Key}");
      var content = item.Content();
      var bad = group.Where(e => e.OrderIndex is { } i && (i < 0 || i >= content.Questions.Count)).ToList();
      if (bad.Count > 0) return Invalid("OrderIndex", $"Item {group.Key} has no question at position {bad[0].OrderIndex}");
      foreach (var e in group.Where(e => e.OrderIndex is null)) content = content with { Explanation = e.Text };
      var byIndex = group.Where(e => e.OrderIndex is not null).ToDictionary(e => e.OrderIndex!.Value, e => e.Text);
      var questions = content.Questions
        .Select((q, i) => byIndex.TryGetValue(i, out var text) ? q with { Explanation = text } : q).ToList();
      var updated = item.Update(content with { Questions = questions });
      if (!updated.IsSuccess) return Result.Invalid(updated.ValidationErrors);
      changed.Add(item);
    }
    foreach (var item in changed) await items.UpdateAsync(item, ct);
    return command.Explanations.Count;
  }

  private static Result<int> Invalid(string field, string message) =>
    Result.Invalid(new ValidationError(field, message, null, ValidationSeverity.Error));
}
