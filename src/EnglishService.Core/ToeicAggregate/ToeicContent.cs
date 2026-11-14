namespace EnglishService.Core.ToeicAggregate;

/// <summary>What an admin edits on a TOEIC item, the same shape for every part (unused fields stay empty):
/// part 1 image (+audio), 2 audio, 3/4 transcript in <see cref="Text"/> (+audio), 6 passage in <see cref="Title"/>/<see cref="Text"/>,
/// 7 <see cref="Passages"/>. Every part has questions; parts 1, 2 and 5 have exactly one.</summary>
public record ToeicContent(
  string? Title,
  string? Text,
  ToeicFile? Image,
  ToeicFile? Audio,
  string? Explanation,
  IReadOnlyList<ToeicPassageContent> Passages,
  IReadOnlyList<ToeicQuestionContent> Questions);

public record ToeicPassageContent(PassagePart7Type Type, string? Title, string Text);

/// <param name="WordIds">Dictionary words this question practises (n-n).</param>
public record ToeicQuestionContent(string? Text, string? Explanation, IReadOnlyList<ToeicAnswerContent> Answers, IReadOnlyList<int>? WordIds = null);

/// <summary>A file stored with the item (no media link): its MIME type and bytes. Part 1 image, parts 1–4 audio.</summary>
public record ToeicFile(string ContentType, byte[] Data)
{
  public const int MaxAudioBytes = 20 * 1024 * 1024;
  public const int MaxImageBytes = 5 * 1024 * 1024;
  public static readonly string[] AudioTypes = ["audio/mpeg", "audio/mp4", "audio/wav", "audio/ogg", "audio/webm"];
  public static readonly string[] ImageTypes = ["image/png", "image/jpeg", "image/webp"];
}

public record ToeicAnswerContent(string Text, bool IsCorrect);
