using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.UseCases.Dictionary;

/// <summary>A root word must exist, must not be the word itself, and must not lead back to it (A → B → A).</summary>
public static class RootWordRules
{
  // ponytail: walks the chain one lookup per level; roots are 1–2 levels deep in practice.
  private const int MaxDepth = 32;

  public static async Task<ValidationError?> CheckAsync(
    IReadRepositoryBase<DictionaryWord> repo, DictionaryWordId? word, DictionaryWordId root, CancellationToken ct)
  {
    if (word is { } self && self == root)
      return new ValidationError("RootWordId", "A word cannot be its own root word.", null, ValidationSeverity.Error);

    DictionaryWordId? current = root;
    for (var depth = 0; current is { } id && depth < MaxDepth; depth++)
    {
      var entity = await repo.GetByIdAsync(id, ct);
      if (entity is null)
        return depth == 0
          ? new ValidationError("RootWordId", $"Root word {root.Value} does not exist.", null, ValidationSeverity.Error)
          : null; // a broken link further up is not this request's problem
      if (word is { } w && entity.RootWordId == w)
        return new ValidationError("RootWordId", "This root word would create a cycle (it derives from this word).", null, ValidationSeverity.Error);
      current = entity.RootWordId;
    }
    return null;
  }
}
