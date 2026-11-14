using EnglishService.Core.Common;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Core.ToeicAggregate;

/// <summary>
/// One TOEIC item of any part: a stimulus (image, audio, transcript, passage(s)) with its questions and answers.
/// The part decides which fields are used and how many questions/answers there are (<see cref="ToeicPartRules"/>);
/// every change goes through <see cref="Create"/> or <see cref="Update"/>, which validate the whole item.
/// Children are edited in place, so their ids are stable.
/// </summary>
public class ToeicItem : EntityBase<ToeicItem, ToeicItemId>, IAggregateRoot
{
  public ToeicPart Part { get; private set; } = ToeicPart.Part1;
  public string? Title { get; private set; }
  public string? Text { get; private set; }
  /// <summary>Photograph of a part 1 item, stored inline.</summary>
  public byte[]? Image { get; private set; }
  public string? ImageContentType { get; private set; }
  /// <summary>Audio file of the item (parts 1–4), stored inline.</summary>
  public byte[]? Audio { get; private set; }
  public string? AudioContentType { get; private set; }
  public string? Explanation { get; private set; }
  public string IdempotencyKey { get; private set; } = string.Empty;
  public DateTime CreatedAt { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  private readonly List<ToeicPassage> _passages = [];
  private readonly List<ToeicQuestion> _questions = [];
  private readonly List<ToeicItemTag> _tags = [];
  private readonly List<ToeicItemKnowledge> _knowledgeLinks = [];
  public IReadOnlyList<ToeicPassage> Passages => _passages;
  public IReadOnlyList<ToeicQuestion> Questions => _questions;
  public IReadOnlyList<ToeicItemTag> Tags => _tags;
  public IReadOnlyList<ToeicItemKnowledge> KnowledgeLinks => _knowledgeLinks;

  private ToeicItem() { } // EF

  public static Result<ToeicItem> Create(ToeicPart part, ToeicContent content)
  {
    var normalized = ToeicPartRules.Normalize(part, content);
    var errors = ToeicPartRules.Validate(part, normalized);
    if (errors.Count > 0) return Result.Invalid(errors);
    var item = new ToeicItem { Part = part, CreatedAt = Now() };
    item.Apply(normalized);
    return item;
  }

  public Result Update(ToeicContent content)
  {
    var normalized = ToeicPartRules.Normalize(Part, content);
    var errors = ToeicPartRules.Validate(Part, normalized);
    if (errors.Count > 0) return Result.Invalid(errors);
    Apply(normalized);
    return Result.Success();
  }

  public void SetTags(IEnumerable<TagId> tagIds)
  {
    _tags.Clear();
    _tags.AddRange(tagIds.Distinct().Select(id => new ToeicItemTag(id)));
  }

  public void SetKnowledgeTopics(IEnumerable<KnowledgeTopicId> topicIds)
  {
    _knowledgeLinks.Clear();
    _knowledgeLinks.AddRange(topicIds.Distinct().Select(id => new ToeicItemKnowledge(id)));
  }

  /// <summary>Content as the rules see it (for the idempotency key and re-validation).</summary>
  public ToeicContent Content() => new(Title, Text, Image is null ? null : new ToeicFile(ImageContentType!, Image), Audio is null ? null : new ToeicFile(AudioContentType!, Audio), Explanation,
    _passages.OrderBy(p => p.OrderIndex).Select(p => new ToeicPassageContent(p.Type, p.Title, p.Text)).ToList(),
    _questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionContent(q.Text, q.Explanation,
      q.Answers.OrderBy(a => a.OrderIndex).Select(a => new ToeicAnswerContent(a.Text, a.IsCorrect)).ToList(),
      q.Words.Select(w => w.DictionaryWordId.Value).ToList())).ToList());

  private void Apply(ToeicContent c)
  {
    Title = c.Title;
    Text = c.Text;
    Image = c.Image?.Data;
    ImageContentType = c.Image?.ContentType;
    Audio = c.Audio?.Data;
    AudioContentType = c.Audio?.ContentType;
    Explanation = c.Explanation;
    UpdatedAt = Now();
    ChildSync.Sync(_passages, p => p.OrderIndex, c.Passages,
      (p, i) => new ToeicPassage(i, p),
      (e, p, i) => e.Update(i, p));
    ChildSync.Sync(_questions, q => q.OrderIndex, c.Questions,
      (q, i) => new ToeicQuestion(i, q),
      (e, q, i) => e.Update(i, q));
    IdempotencyKey = ToeicPartRules.IdempotencyKey(Part, c);
  }

  private static DateTime Now() => DateTime.UtcNow.AddHours(7);
}

public class ToeicPassage : EntityBase<ToeicPassage, ToeicPassageId>
{
  public int OrderIndex { get; private set; }
  public PassagePart7Type Type { get; private set; } = PassagePart7Type.Article;
  public string? Title { get; private set; }
  public string Text { get; private set; } = string.Empty;

  private ToeicPassage() { } // EF
  internal ToeicPassage(int orderIndex, ToeicPassageContent c) => Update(orderIndex, c);

  internal void Update(int orderIndex, ToeicPassageContent c)
  {
    OrderIndex = orderIndex;
    Type = c.Type;
    Title = c.Title;
    Text = c.Text;
  }
}

public class ToeicQuestion : EntityBase<ToeicQuestion, ToeicQuestionId>
{
  public int OrderIndex { get; private set; }
  public string? Text { get; private set; }
  public string? Explanation { get; private set; }
  private readonly List<ToeicAnswer> _answers = [];
  private readonly List<ToeicQuestionWord> _words = [];
  public IReadOnlyList<ToeicAnswer> Answers => _answers;
  public IReadOnlyList<ToeicQuestionWord> Words => _words;

  private ToeicQuestion() { } // EF
  internal ToeicQuestion(int orderIndex, ToeicQuestionContent c) => Update(orderIndex, c);

  internal void Update(int orderIndex, ToeicQuestionContent c)
  {
    OrderIndex = orderIndex;
    Text = c.Text;
    Explanation = c.Explanation;
    ChildSync.Sync(_answers, a => a.OrderIndex, c.Answers,
      (a, i) => new ToeicAnswer(i, a),
      (e, a, i) => e.Update(i, a));
    var wordIds = (c.WordIds ?? []).Where(id => id > 0).Distinct().ToList();
    _words.RemoveAll(w => !wordIds.Contains(w.DictionaryWordId.Value));
    foreach (var id in wordIds.Where(id => _words.All(w => w.DictionaryWordId.Value != id)))
      _words.Add(new ToeicQuestionWord(DictionaryWordId.From(id)));
  }
}

public class ToeicAnswer : EntityBase<ToeicAnswer, ToeicAnswerId>
{
  public int OrderIndex { get; private set; }
  public string Text { get; private set; } = string.Empty;
  public bool IsCorrect { get; private set; }

  private ToeicAnswer() { } // EF
  internal ToeicAnswer(int orderIndex, ToeicAnswerContent c) => Update(orderIndex, c);

  internal void Update(int orderIndex, ToeicAnswerContent c)
  {
    OrderIndex = orderIndex;
    Text = c.Text;
    IsCorrect = c.IsCorrect;
  }
}

/// <summary>Dictionary word a question practises (n-n join row; the question id is the owner's key).</summary>
public class ToeicQuestionWord
{
  public DictionaryWordId DictionaryWordId { get; private set; }
  public DictionaryWord? Word { get; private set; }
  private ToeicQuestionWord() { } // EF
  internal ToeicQuestionWord(DictionaryWordId wordId) => DictionaryWordId = wordId;
}

/// <summary>Tag of an item (join row; the item id is the owner's key).</summary>
public class ToeicItemTag
{
  public TagId TagId { get; private set; }
  public Tag? Tag { get; private set; }
  private ToeicItemTag() { } // EF
  internal ToeicItemTag(TagId tagId) => TagId = tagId;
}

/// <summary>Knowledge topic an item practises (join row to the replica).</summary>
public class ToeicItemKnowledge
{
  public KnowledgeTopicId KnowledgeTopicId { get; private set; }
  public KnowledgeTopic? KnowledgeTopic { get; private set; }
  private ToeicItemKnowledge() { } // EF
  internal ToeicItemKnowledge(KnowledgeTopicId topicId) => KnowledgeTopicId = topicId;
}
