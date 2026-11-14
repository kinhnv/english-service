using Microsoft.EntityFrameworkCore;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Services;

namespace EnglishService.UnitTests.Knowledge;

public class ListKnowledgeTopicsQueryServiceTests
{
    [Fact]
    public async Task FiltersByTitle_OrdersByTitle_AndTakes()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.KnowledgeTopics.AddRange(
            new KnowledgeTopic(KnowledgeTopicId.From(1), "Tenses"),
            new KnowledgeTopic(KnowledgeTopicId.From(2), "Articles"),
            new KnowledgeTopic(KnowledgeTopicId.From(3), "Past tenses"));
        await db.SaveChangesAsync();
        var svc = new ListKnowledgeTopicsQueryService(db);

        (await svc.ListAsync("enses", 10, default)).Select(t => t.Id).ShouldBe([3, 1]);
        (await svc.ListAsync(null, 2, default)).Select(t => t.Title).ShouldBe(["Articles", "Past tenses"]);
    }
}
