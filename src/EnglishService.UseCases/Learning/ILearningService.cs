namespace EnglishService.UseCases.Learning;

/// <summary>What the English learning PWA reads and writes: every word and the TOEIC reading items (it builds and
/// checks questions itself), and the signed-in user's per-word and per-question scores (through <see cref="SyncAsync"/>).</summary>
public interface ILearningService
{
  Task<LearningContentDto> GetContentAsync(CancellationToken ct);

  /// <summary>Adds each delta to the user's score and applies each personal word tag/untag (in order) unless
  /// <paramref name="batchId"/> was applied before (retry), then returns all the user's scores and word marks.
  /// Deltas and marks of words/questions/items deleted meanwhile are dropped.</summary>
  Task<LearningScoresDto> SyncAsync(int userId, Guid batchId, IReadOnlyList<WordScoreDelta> words,
    IReadOnlyList<ToeicScoreDelta> toeic, IReadOnlyList<WordMarkOp> marks, CancellationToken ct);
}

public record LearningWordDto(int Id, string Word, string WordType, string? Pronunciation, string Meaning, int? RootWordId, IReadOnlyList<string> Tags);

/// <summary>A TOEIC item of any part. Parts 1–4 (listening): files are not inlined — <see cref="HasImage"/> /
/// <see cref="HasAudio"/> say whether GET /api/toeic/{resource}/{Id}/image|audio has one; <see cref="Text"/> is the
/// part 3/4 transcript (part 2's question is its only question's text). Part 6: <see cref="Text"/> has 3 or 4 "_____"
/// blanks, one per question (no question text). Part 7: <see cref="Passages"/>. <see cref="Tags"/>: tag names, e.g. the
/// book and test ("Economy TOEIC 1", "Test 01") the PWA groups a full timed test by.</summary>
public record LearningToeicItemDto(int Id, int Part, string? Title, string? Text, string? Explanation,
  IReadOnlyList<LearningToeicPassageDto> Passages, IReadOnlyList<LearningToeicQuestionDto> Questions,
  bool HasImage = false, bool HasAudio = false, IReadOnlyList<string>? Tags = null);

public record LearningToeicPassageDto(string Type, string? Title, string Text);

/// <param name="KnowledgeIds">knowledge-service lessons this question practises (e.g. its grammar point).</param>
/// <param name="WordIds">Dictionary words linked to this question (its text, answers, passage): the PWA picks new words
/// to learn from the questions the user has answered, and quotes the question as the word's example.</param>
public record LearningToeicQuestionDto(int Id, string? Text, string? Explanation, IReadOnlyList<LearningToeicAnswerDto> Answers,
  IReadOnlyList<int>? KnowledgeIds = null, IReadOnlyList<int>? WordIds = null);

public record LearningToeicAnswerDto(string Text, bool IsCorrect);

/// <param name="UpdatedAt">When the score last changed (server time, UTC+7 without offset): the PWA schedules the next
/// review from it (spaced repetition), so the schedule follows the user across devices.</param>
public record WordScoreDto(int WordId, int Score, DateTime? UpdatedAt = null);

public record WordScoreDelta(int WordId, int Delta);

public record ToeicScoreDto(int QuestionId, int Score);

public record ToeicScoreDelta(int QuestionId, int Delta);

/// <summary>Put (<paramref name="Marked"/> true) or take off a personal tag ("hard" / "unknown") on a dictionary word.</summary>
public record WordMarkOp(int WordId, string Tag, bool Marked);

public record WordMarkDto(int WordId, string Tag);

public record LearningScoresDto(IReadOnlyList<WordScoreDto> Words, IReadOnlyList<ToeicScoreDto> Toeic, IReadOnlyList<WordMarkDto> Marks);

public record LearningContentDto(IReadOnlyList<LearningWordDto> Words, IReadOnlyList<LearningToeicItemDto> Toeic);
