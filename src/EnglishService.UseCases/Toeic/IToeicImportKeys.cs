using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic;

/// <summary>One-time import keys (see <see cref="ToeicImportKey"/>).</summary>
public interface IToeicImportKeys
{
  /// <summary>A new random key for one import of <paramref name="part"/>; only its hash is stored.</summary>
  Task<(string Key, DateTime ExpiresAt)> CreateAsync(ToeicPart part, CancellationToken ct);

  /// <summary>
  /// Runs <paramref name="work"/> once for a valid, unexpired key. The key row is deleted inside one transaction with
  /// the work: committed when the work says so (the key is used up), rolled back otherwise (the key stays usable).
  /// A concurrent call with the same key waits on the delete and then finds nothing. Null = unknown, used or expired key.
  /// </summary>
  Task<T?> UseOnceAsync<T>(string key, Func<ToeicPart, Task<(T Result, bool Commit)>> work, CancellationToken ct) where T : class;
}
