using EnglishService.Core.Common;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart2 : EntityBase<ToeicQuestionPart2, ToeicQuestionPart2Id>, IAggregateRoot
{
  public string? AudioUrl { get; private set; }
  public string QuestionText { get; private set; }
  public string? Explanation { get; private set; }
  public string? IdempotencyKey { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  public ICollection<ToeicPart2Answer> Answers { get; private set; } = [];
  public ICollection<ToeicQuestionPart2Tag> ToeicQuestionPart2Tags { get; private set; } = [];
  public ICollection<ToeicPart2Knowledge> KnowledgeLinks { get; private set; } = [];

  public ToeicQuestionPart2(string? audioUrl, string questionText, string? explanation)
  {
    AudioUrl = audioUrl;
    QuestionText = questionText;
    Explanation = explanation;
    CreatedAt = DateTime.UtcNow.AddHours(7);
    UpdatedAt = DateTime.UtcNow.AddHours(7);
  }

  public ToeicQuestionPart2 Update(string? audioUrl, string questionText, string? explanation)
  {
    AudioUrl = audioUrl;
    QuestionText = questionText;
    Explanation = explanation;
    UpdatedAt = DateTime.UtcNow.AddHours(7);
    return this;
  }

  public void RecomputeIdempotencyKey()
    => IdempotencyKey = ComputeIdempotencyKey(QuestionText, Answers.Select(a => a.Text));

  public static string ComputeIdempotencyKey(string questionText, IEnumerable<string> answerTexts)
  {
    var answersPart = string.Join("|", answerTexts.Select(a => a.Trim().ToLowerInvariant()).OrderBy(a => a, StringComparer.Ordinal));
    return IdempotencyKeyHasher.Compute($"{questionText.Trim().ToLowerInvariant()}|{answersPart}");
  }
}
