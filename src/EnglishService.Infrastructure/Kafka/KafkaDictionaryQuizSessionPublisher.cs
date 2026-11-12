using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Infrastructure.Kafka.Protos;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.Infrastructure.Kafka;

// Singleton. Fire-and-forget like MyAssistant's KnowledgeTopic publisher: requests never wait on the broker.
public sealed class KafkaDictionaryQuizSessionPublisher : IDictionaryQuizSessionPublisher, IDisposable
{
  private const string DateFormat = "yyyy-MM-ddTHH:mm:ss.fffffff";

  private readonly KafkaOptions _options;
  private readonly ILogger<KafkaDictionaryQuizSessionPublisher> _logger;
  private readonly Lazy<CachedSchemaRegistryClient> _registry;
  private readonly Lazy<IProducer<string, DictionaryQuizSessionScore>> _producer;

  public KafkaDictionaryQuizSessionPublisher(IOptions<KafkaOptions> options, ILogger<KafkaDictionaryQuizSessionPublisher> logger)
  {
    _options = options.Value;
    _logger = logger;
    _registry = new(() => new CachedSchemaRegistryClient(new SchemaRegistryConfig { Url = _options.SchemaRegistryUrl }));
    _producer = new(() =>
      new ProducerBuilder<string, DictionaryQuizSessionScore>(new ProducerConfig { BootstrapServers = _options.BootstrapServers })
        .SetValueSerializer(new ProtobufSerializer<DictionaryQuizSessionScore>(_registry.Value))
        .Build());
  }

  public static DictionaryQuizSessionScore ToScore(DictionaryQuizSession session) => new()
  {
    Id = session.Id.Value,
    UserId = session.UserId.Value,
    StartedAt = session.StartedAt.ToString(DateFormat),
    Score = 2 * session.CorrectCount - session.TotalQuestions,
  };

  public bool Publish(DictionaryQuizSession session)
  {
    if (!_options.Enabled) return false;
    _ = ProduceAsync(ToScore(session));
    return true;
  }

  private async Task ProduceAsync(DictionaryQuizSessionScore value)
  {
    try
    {
      await _producer.Value.ProduceAsync(_options.DictionaryQuizSessionTopicName,
        new Message<string, DictionaryQuizSessionScore> { Key = value.Id.ToString(), Value = value });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Kafka publish failed for DictionaryQuizSession {SessionId}", value.Id);
    }
  }

  public void Dispose()
  {
    if (_producer.IsValueCreated)
    {
      _producer.Value.Flush(TimeSpan.FromSeconds(10));
      _producer.Value.Dispose();
    }
    if (_registry.IsValueCreated) _registry.Value.Dispose();
  }
}
