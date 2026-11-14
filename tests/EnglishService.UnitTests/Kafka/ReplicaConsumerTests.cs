using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Kafka;
using Microsoft.EntityFrameworkCore;

namespace EnglishService.UnitTests.Kafka;

public class ReplicaConsumerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Fact]
    public async Task KnowledgeTopic_InsertRenameDelete()
    {
        var db = CreateDb();

        await ReplicaConsumer.ApplyKnowledgeTopicAsync(db, 5, "Tenses", default);
        await ReplicaConsumer.ApplyKnowledgeTopicAsync(db, 5, "Verb tenses", default);
        (await db.KnowledgeTopics.SingleAsync()).Title.ShouldBe("Verb tenses");
        (await db.KnowledgeTopics.SingleAsync()).Id.ShouldBe(KnowledgeTopicId.From(5));

        await ReplicaConsumer.ApplyKnowledgeTopicAsync(db, 5, null, default);
        (await db.KnowledgeTopics.CountAsync()).ShouldBe(0);

        await ReplicaConsumer.ApplyKnowledgeTopicAsync(db, 6, null, default); // tombstone for unknown id is a no-op
    }
}
