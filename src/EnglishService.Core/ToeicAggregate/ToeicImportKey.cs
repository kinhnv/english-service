namespace EnglishService.Core.ToeicAggregate;

/// <summary>
/// One-time key that lets a caller without a user token run one import of one part (bulk upload of TOEIC items with
/// their image/audio files by a script, outside the MCP payload limits). Only the SHA-256 of the key is stored; the row
/// is deleted in the same transaction as the import it allows, so a key works once.
/// </summary>
public class ToeicImportKey
{
  public int Id { get; private set; }
  public string KeyHash { get; private set; } = string.Empty;
  public int Part { get; private set; }
  public DateTime ExpiresAt { get; private set; }
  public DateTime CreatedAt { get; private set; }

  private ToeicImportKey() { }

  public ToeicImportKey(string keyHash, ToeicPart part, DateTime createdAt, DateTime expiresAt)
  {
    KeyHash = keyHash;
    Part = part.Value;
    CreatedAt = createdAt;
    ExpiresAt = expiresAt;
  }
}
