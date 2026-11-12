using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicQuestionPart2Tag
{
  public ToeicQuestionPart2Id ToeicQuestionPart2Id { get; private set; }
  public TagId TagId { get; private set; }

  public Tag? Tag { get; private set; }

  public ToeicQuestionPart2Tag(TagId tagId)
  {
    TagId = tagId;
  }
}
