using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart6Tag : IAggregateRoot
{
  public ToeicPassagePart6Id ToeicPassagePart6Id { get; private set; }
  public TagId TagId { get; private set; }

  public ToeicPassagePart6? Passage { get; private set; }
  public Tag? Tag { get; private set; }

  public ToeicPart6Tag(ToeicPassagePart6Id toeicPassagePart6Id, TagId tagId)
  {
    ToeicPassagePart6Id = toeicPassagePart6Id;
    TagId = tagId;
  }
}
