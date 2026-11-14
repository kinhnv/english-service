namespace EnglishService.Core.ToeicAggregate;

/// <summary>What an admin edits on a TOEIC item, the same shape for every part (unused fields stay empty):
/// part 1 image (+audio), 2 audio, 3/4 transcript in <see cref="Text"/> (+audio), 6 passage in <see cref="Title"/>/<see cref="Text"/>,
/// 7 <see cref="Passages"/>. Every part has questions; parts 1, 2 and 5 have exactly one.</summary>
public record ToeicContent(
  string? Title,
  string? Text,
  string? ImageUrl,
  string? AudioUrl,
  string? Explanation,
  IReadOnlyList<ToeicPassageContent> Passages,
  IReadOnlyList<ToeicQuestionContent> Questions);

public record ToeicPassageContent(PassagePart7Type Type, string? Title, string Text);

public record ToeicQuestionContent(string? Text, string? Explanation, IReadOnlyList<ToeicAnswerContent> Answers);

public record ToeicAnswerContent(string Text, bool IsCorrect);
