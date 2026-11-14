namespace EnglishService.UseCases.Common;

/// <summary>
/// Edits a child collection in place instead of clear-and-recreate, so child ids survive an update: quiz history
/// (session answers) and per-user scores point at question and answer ids.
/// </summary>
public static class ChildSync
{
  /// <summary>Pairs existing children (sorted by <paramref name="order"/>) with <paramref name="inputs"/> by position:
  /// updates the pairs, adds what is missing, removes the surplus. Returns the removed children.</summary>
  public static List<TChild> Sync<TChild, TInput>(
    ICollection<TChild> children,
    Func<TChild, int> order,
    IReadOnlyList<TInput> inputs,
    Func<TInput, int, TChild> create,
    Action<TChild, TInput, int> update)
  {
    var existing = children.OrderBy(order).ToList();
    for (var i = 0; i < inputs.Count; i++)
    {
      if (i < existing.Count) update(existing[i], inputs[i], i);
      else children.Add(create(inputs[i], i));
    }
    var removed = existing.Skip(inputs.Count).ToList();
    foreach (var child in removed) children.Remove(child);
    return removed;
  }
}
