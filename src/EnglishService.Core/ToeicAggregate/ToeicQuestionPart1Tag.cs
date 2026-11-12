using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart1Tag
{
  public ToeicQuestionPart1Id ToeicQuestionPart1Id { get; private set; }
  public TagId TagId { get; private set; }

  public Tag? Tag { get; private set; }

  public ToeicQuestionPart1Tag(TagId tagId)
  {
    TagId = tagId;
  }
}
