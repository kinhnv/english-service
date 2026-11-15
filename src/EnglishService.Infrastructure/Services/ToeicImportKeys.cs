using System.Security.Cryptography;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Services;

public class ToeicImportKeys(AppDbContext db) : IToeicImportKeys
{
  public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

  private static DateTime Now => DateTime.UtcNow.AddHours(7);

  public static string Hash(string key) => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(key)));

  public async Task<(string Key, DateTime ExpiresAt)> CreateAsync(ToeicPart part, CancellationToken ct)
  {
    var key = Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
    var row = new ToeicImportKey(Hash(key), part, Now, Now + Lifetime);
    db.ToeicImportKeys.Add(row);
    await db.SaveChangesAsync(ct);
    return (key, row.ExpiresAt);
  }

  public async Task<T?> UseOnceAsync<T>(string key, Func<ToeicPart, Task<(T Result, bool Commit)>> work, CancellationToken ct) where T : class
  {
    if (string.IsNullOrWhiteSpace(key)) return null;
    var hash = Hash(key);
    await using var tx = await db.Database.BeginTransactionAsync(ct);
    var row = await db.ToeicImportKeys.AsNoTracking().FirstOrDefaultAsync(k => k.KeyHash == hash && k.ExpiresAt > Now, ct);
    // The delete takes the row lock: a second caller blocks here and then deletes nothing.
    if (row is null || await db.ToeicImportKeys.Where(k => k.Id == row.Id).ExecuteDeleteAsync(ct) == 0) return null;

    var (result, commit) = await work(ToeicPart.FromValue(row.Part));
    if (commit) await tx.CommitAsync(ct);
    else await tx.RollbackAsync(ct);
    return result;
  }

  private static string Base64UrlEncode(byte[] bytes) =>
    Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
