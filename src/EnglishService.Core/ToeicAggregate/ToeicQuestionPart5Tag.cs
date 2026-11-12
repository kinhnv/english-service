using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart5Tag : IAggregateRoot
{
  public ToeicQuestionPart5Id ToeicQuestionPart5Id { get; private set; }
  public TagId TagId { get; private set; }

  public ToeicQuestionPart5? Question { get; private set; }
  public Tag? Tag { get; private set; }

  public ToeicQuestionPart5Tag(ToeicQuestionPart5Id toeicQuestionPart5Id, TagId tagId)
  {
    ToeicQuestionPart5Id = toeicQuestionPart5Id;
    TagId = tagId;
  }
}
