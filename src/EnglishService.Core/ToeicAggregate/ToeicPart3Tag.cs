using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart3Tag : IAggregateRoot
{
  public ToeicConversationPart3Id ToeicConversationPart3Id { get; private set; }
  public TagId TagId { get; private set; }

  public ToeicConversationPart3? Conversation { get; private set; }
  public Tag? Tag { get; private set; }

  private ToeicPart3Tag() { }

  public ToeicPart3Tag(ToeicConversationPart3Id conversationId, TagId tagId)
  {
    ToeicConversationPart3Id = conversationId;
    TagId = tagId;
  }
}
