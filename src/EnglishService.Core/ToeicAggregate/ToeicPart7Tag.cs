using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart7Tag : IAggregateRoot
{
  public ToeicPassageSetPart7Id ToeicPassageSetPart7Id { get; private set; }
  public TagId TagId { get; private set; }

  public Tag? Tag { get; private set; }

  public ToeicPart7Tag(ToeicPassageSetPart7Id toeicPassageSetPart7Id, TagId tagId)
  {
    ToeicPassageSetPart7Id = toeicPassageSetPart7Id;
    TagId = tagId;
  }
}
