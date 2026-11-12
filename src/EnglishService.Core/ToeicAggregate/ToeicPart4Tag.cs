using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart4Tag : IAggregateRoot
{
  public ToeicTalkPart4Id ToeicTalkPart4Id { get; private set; }
  public TagId TagId { get; private set; }

  public ToeicTalkPart4? Talk { get; private set; }
  public Tag? Tag { get; private set; }

  private ToeicPart4Tag() { }

  public ToeicPart4Tag(ToeicTalkPart4Id talkId, TagId tagId)
  {
    ToeicTalkPart4Id = talkId;
    TagId = tagId;
  }
}
