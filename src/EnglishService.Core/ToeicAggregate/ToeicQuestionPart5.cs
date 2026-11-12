using EnglishService.Core.Common;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart5 : EntityBase<ToeicQuestionPart5, ToeicQuestionPart5Id>, IAggregateRoot
{
  public string Text { get; private set; }
  public string? Explanation { get; private set; }
  public string? IdempotencyKey { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  public ICollection<ToeicAnswer> Answers { get; private set; } = [];
  public ICollection<ToeicQuestionPart5Tag> ToeicQuestionPart5Tags { get; private set; } = [];
  public ICollection<ToeicQuestionPart5Knowledge> KnowledgeLinks { get; private set; } = [];

  public ToeicQuestionPart5(string text, string? explanation)
  {
    Text = text;
    Explanation = explanation;
    CreatedAt = DateTime.UtcNow.AddHours(7);
    UpdatedAt = DateTime.UtcNow.AddHours(7);
  }

  public ToeicQuestionPart5 Update(string text, string? explanation)
  {
    Text = text;
    Explanation = explanation;
    UpdatedAt = DateTime.UtcNow.AddHours(7);
    return this;
  }

  public void RecomputeIdempotencyKey(IEnumerable<string> answerTexts)
    => IdempotencyKey = ComputeIdempotencyKey(Text, answerTexts);

  public static string ComputeIdempotencyKey(string text, IEnumerable<string> answerTexts)
  {
    var answersPart = string.Join("|", answerTexts.Select(a => a.Trim().ToLowerInvariant()).OrderBy(a => a, StringComparer.Ordinal));
    return IdempotencyKeyHasher.Compute($"{text.Trim().ToLowerInvariant()}||{answersPart}");
  }
}
