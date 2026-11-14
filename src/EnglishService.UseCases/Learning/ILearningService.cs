namespace EnglishService.UseCases.Learning;

/// <summary>What the English learning PWA reads and writes: every word (it builds questions itself) and the
/// signed-in user's per-word scores (read and written through <see cref="SyncAsync"/>).</summary>
public interface ILearningService
{
  Task<LearningContentDto> GetContentAsync(CancellationToken ct);

  /// <summary>Adds each delta to the user's score unless <paramref name="batchId"/> was applied before (retry), then
  /// returns all the user's scores. Deltas of words deleted meanwhile are dropped.</summary>
  Task<IReadOnlyList<WordScoreDto>> SyncAsync(int userId, Guid batchId, IReadOnlyList<WordScoreDelta> deltas, CancellationToken ct);
}

public record LearningWordDto(int Id, string Word, string WordType, string? Pronunciation, string Meaning, int? RootWordId, IReadOnlyList<string> Tags);

public record WordScoreDto(int WordId, int Score);

public record WordScoreDelta(int WordId, int Delta);

public record LearningContentDto(IReadOnlyList<LearningWordDto> Words);
