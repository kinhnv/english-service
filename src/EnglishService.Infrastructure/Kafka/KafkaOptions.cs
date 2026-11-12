namespace EnglishService.Infrastructure.Kafka;

public class KafkaOptions
{
  public const string SectionName = "Kafka";

  public bool Enabled { get; set; }
  public string BootstrapServers { get; set; } = string.Empty;
  public string SchemaRegistryUrl { get; set; } = string.Empty;
  public string GroupId { get; set; } = "english-service";

  // Consumed (partial replicas of other services' tables)
  public string KnowledgeTopicName { get; set; } = "my-assistant.knowledge-topic";
  public string UserTopicName { get; set; } = "user-service.user";

  // Produced
  public string DictionaryQuizSessionTopicName { get; set; } = "english.dictionary-quiz-session";
}
