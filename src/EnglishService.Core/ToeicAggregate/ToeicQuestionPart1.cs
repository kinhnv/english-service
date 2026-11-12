using EnglishService.Core.Common;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart1 : EntityBase<ToeicQuestionPart1, ToeicQuestionPart1Id>, IAggregateRoot
{
  public string ImageUrl { get; private set; }
  public string? AudioUrl { get; private set; }
  public string? Explanation { get; private set; }
  public string? IdempotencyKey { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  public ICollection<ToeicPart1Answer> Answers { get; private set; } = [];
  public ICollection<ToeicQuestionPart1Tag> ToeicQuestionPart1Tags { get; private set; } = [];
  public ICollection<ToeicPart1Knowledge> KnowledgeLinks { get; private set; } = [];

  public ToeicQuestionPart1(string imageUrl, string? audioUrl, string? explanation)
  {
    ImageUrl = imageUrl;
    AudioUrl = audioUrl;
    Explanation = explanation;
    CreatedAt = DateTime.UtcNow.AddHours(7);
    UpdatedAt = DateTime.UtcNow.AddHours(7);
    RecomputeIdempotencyKey();
  }

  public ToeicQuestionPart1 Update(string imageUrl, string? audioUrl, string? explanation)
  {
    ImageUrl = imageUrl;
    AudioUrl = audioUrl;
    Explanation = explanation;
    UpdatedAt = DateTime.UtcNow.AddHours(7);
    RecomputeIdempotencyKey();
    return this;
  }

  public void RecomputeIdempotencyKey() => IdempotencyKey = ComputeIdempotencyKey(ImageUrl, AudioUrl);

  public static string ComputeIdempotencyKey(string imageUrl, string? audioUrl)
    => IdempotencyKeyHasher.Compute($"{imageUrl.ToLowerInvariant()}||{(audioUrl ?? string.Empty).ToLowerInvariant()}");
}
