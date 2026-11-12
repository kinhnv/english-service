using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Microsoft.Extensions.Hosting;

namespace EnglishService.Infrastructure.Kafka;

// Creates the topics this service produces as compacted if missing (broker auto-create would use cleanup.policy=delete).
// Never alters an existing topic; failures only log a warning so startup is not blocked.
public sealed class KafkaTopicInitializer(IOptions<KafkaOptions> options, ILogger<KafkaTopicInitializer> logger)
  : IHostedService
{
  public async Task StartAsync(CancellationToken cancellationToken)
  {
    var opts = options.Value;
    string[] topics = [opts.DictionaryQuizSessionTopicName];
    try
    {
      using var admin = new AdminClientBuilder(new AdminClientConfig { BootstrapServers = opts.BootstrapServers }).Build();
      // All-topics metadata: a per-topic request could trigger broker auto-create with the wrong policy.
      var metadata = admin.GetMetadata(TimeSpan.FromSeconds(10));
      var missing = topics.Where(name => !metadata.Topics.Any(t => t.Topic == name && !t.Error.IsError)).ToList();
      if (missing.Count == 0) return;

      await admin.CreateTopicsAsync(missing.Select(name => new TopicSpecification
      {
        Name = name,
        NumPartitions = 1,
        ReplicationFactor = 1,
        Configs = new() { ["cleanup.policy"] = "compact" },
      }));
      logger.LogInformation("Created compacted Kafka topics {Topics}", string.Join(", ", missing));
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Kafka topic initialization for {Topics} failed", string.Join(", ", topics));
    }
  }

  public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
