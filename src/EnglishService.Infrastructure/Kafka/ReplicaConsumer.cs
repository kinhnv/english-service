using Confluent.Kafka;
using Confluent.Kafka.SyncOverAsync;
using Confluent.SchemaRegistry.Serdes;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Infrastructure.Kafka.Protos;
using Microsoft.Extensions.Hosting;

namespace EnglishService.Infrastructure.Kafka;

/// <summary>
/// Keeps the partial replica of MyAssistant's KnowledgeTopics (id/title) in sync
/// from compacted Kafka topics. Offsets are committed only after the row is saved, so a crash replays.
/// </summary>
public sealed class ReplicaConsumer(IOptions<KafkaOptions> options, IServiceScopeFactory scopes, ILogger<ReplicaConsumer> logger)
  : BackgroundService
{
  private readonly IDeserializer<KnowledgeTopicState> _topicDeserializer = new ProtobufDeserializer<KnowledgeTopicState>().AsSyncOverAsync();

  protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
    Task.Run(() => Run(stoppingToken), stoppingToken);

  private async Task Run(CancellationToken ct)
  {
    var opts = options.Value;
    using var consumer = new ConsumerBuilder<string, byte[]?>(new ConsumerConfig
    {
      BootstrapServers = opts.BootstrapServers,
      GroupId = opts.GroupId,
      AutoOffsetReset = AutoOffsetReset.Earliest,
      EnableAutoCommit = false,
    }).Build();
    consumer.Subscribe([opts.KnowledgeTopicName]);

    while (!ct.IsCancellationRequested)
    {
      ConsumeResult<string, byte[]?>? record = null;
      try
      {
        record = consumer.Consume(ct);
        await ApplyAsync(record, opts, ct);
        consumer.Commit(record);
      }
      catch (OperationCanceledException) when (ct.IsCancellationRequested)
      {
        break;
      }
      catch (Exception ex)
      {
        logger.LogError(ex, "Replica sync failed at {Topic} key {Key}; retrying", record?.Topic, record?.Message.Key);
        if (record is not null) consumer.Seek(record.TopicPartitionOffset);
        await Task.Delay(TimeSpan.FromSeconds(5), ct);
      }
    }
    consumer.Close();
  }

  private async Task ApplyAsync(ConsumeResult<string, byte[]?> record, KafkaOptions opts, CancellationToken ct)
  {
    if (!int.TryParse(record.Message.Key, out var id) || id <= 0) return;
    var value = record.Message.Value;
    var context = new SerializationContext(MessageComponentType.Value, record.Topic);

    using var scope = scopes.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (record.Topic == opts.KnowledgeTopicName)
      await ApplyKnowledgeTopicAsync(db, id, value is null ? null : _topicDeserializer.Deserialize(value, false, context).Title, ct);
  }

  /// <summary>Upsert, or delete when <paramref name="title"/> is null (tombstone).</summary>
  public static async Task ApplyKnowledgeTopicAsync(AppDbContext db, int id, string? title, CancellationToken ct)
  {
    var topicId = KnowledgeTopicId.From(id);
    var existing = await db.KnowledgeTopics.FindAsync([topicId], ct);
    if (title is null) { if (existing is not null) db.KnowledgeTopics.Remove(existing); }
    else if (existing is null) db.KnowledgeTopics.Add(new KnowledgeTopic(topicId, title));
    else existing.Rename(title);
    await db.SaveChangesAsync(ct);
  }

}
