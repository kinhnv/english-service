namespace EnglishService.Core.KnowledgeAggregate;

/// <summary>
/// Read-only replica of MyAssistant's KnowledgeTopics (id + title only), kept in sync from
/// Kafka topic <c>my-assistant.knowledge-topic</c>. A tombstone deletes it, which cascades to the TOEIC links.
/// </summary>
public class KnowledgeTopic : EntityBase<KnowledgeTopic, KnowledgeTopicId>, IAggregateRoot
{
    public string Title { get; private set; }

    public KnowledgeTopic(KnowledgeTopicId id, string title)
    {
        Id = id;
        Title = title;
    }

    public void Rename(string title) => Title = title;
}
