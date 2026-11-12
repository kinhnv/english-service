using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicSessionTag
{
  public ToeicSessionId ToeicSessionId { get; private set; }
  public TagId TagId { get; private set; }

  public ToeicSession? Session { get; private set; }
  public Tag? Tag { get; private set; }

  public ToeicSessionTag(TagId tagId)
  {
    TagId = tagId;
  }
}
