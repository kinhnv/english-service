using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Toeic;
using Microsoft.EntityFrameworkCore;

namespace EnglishService.UnitTests.Toeic;

public class ListToeicQuestionsByKnowledgeTopicQueryServiceTests
{
    private static void SetId(object entity, object typedId) =>
        entity.GetType().BaseType!.GetProperty("Id")!.SetValue(entity, typedId);

    [Fact]
    public async Task ListAsync_LinksFromMultipleParts_SortedByPartThenIdAndTruncated()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.KnowledgeTopics.Add(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic"));

        var part5 = new ToeicQuestionPart5(new string('x', 150), null);
        SetId(part5, ToeicQuestionPart5Id.From(4));
        part5.KnowledgeLinks.Add(new ToeicQuestionPart5Knowledge(KnowledgeTopicId.From(1)));
        db.ToeicQuestionPart5s.Add(part5);

        foreach (var id in new[] { 2, 1 })
        {
            var q = new ToeicQuestionPart1($"img-{id}.jpg", null, null);
            SetId(q, ToeicQuestionPart1Id.From(id));
            q.KnowledgeLinks.Add(new ToeicPart1Knowledge(KnowledgeTopicId.From(1)));
            db.ToeicQuestionPart1s.Add(q);
        }
        await db.SaveChangesAsync();

        var result = await new ListToeicQuestionsByKnowledgeTopicQueryService(db).ListAsync(1, default);

        result.Select(r => (r.Part, r.Id)).ShouldBe([("part1", 1), ("part1", 2), ("part5", 4)]);
        result[2].DisplayText.Length.ShouldBe(100);
    }

    [Fact]
    public async Task ListAsync_ItemsFromAllParts_HasCorrectPartString()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.KnowledgeTopics.Add(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic"));

        var p1 = new ToeicQuestionPart1("img.jpg", null, null);
        SetId(p1, ToeicQuestionPart1Id.From(10));
        p1.KnowledgeLinks.Add(new ToeicPart1Knowledge(KnowledgeTopicId.From(1)));
        db.ToeicQuestionPart1s.Add(p1);

        // Part2
        var p2 = new ToeicQuestionPart2("audio.mp3", "Q2", null);
        SetId(p2, ToeicQuestionPart2Id.From(20));
        p2.KnowledgeLinks.Add(new ToeicPart2Knowledge(KnowledgeTopicId.From(1)));
        db.ToeicQuestionPart2s.Add(p2);

        // Part3
        var p3 = new ToeicConversationPart3(null, "C3", null);
        SetId(p3, ToeicConversationPart3Id.From(30));
        p3.KnowledgeLinks.Add(new ToeicPart3Knowledge(ToeicConversationPart3Id.From(30), KnowledgeTopicId.From(1)));
        db.ToeicConversationPart3s.Add(p3);

        // Part4
        var p4 = new ToeicTalkPart4(null, "T4", null);
        SetId(p4, ToeicTalkPart4Id.From(40));
        p4.KnowledgeLinks.Add(new ToeicPart4Knowledge(KnowledgeTopicId.From(1)));
        db.ToeicTalkPart4s.Add(p4);

        // Part5
        var p5 = new ToeicQuestionPart5("P5", null);
        SetId(p5, ToeicQuestionPart5Id.From(50));
        p5.KnowledgeLinks.Add(new ToeicQuestionPart5Knowledge(KnowledgeTopicId.From(1)));
        db.ToeicQuestionPart5s.Add(p5);

        // Part6
        var p6 = new ToeicPassagePart6(null, "P6 text", null);
        SetId(p6, ToeicPassagePart6Id.From(60));
        p6.KnowledgeLinks.Add(new ToeicPart6Knowledge(ToeicPassagePart6Id.From(60), KnowledgeTopicId.From(1)));
        db.ToeicPassagePart6s.Add(p6);

        // Part7
        var p7 = new ToeicPassageSetPart7(1, null);
        SetId(p7, ToeicPassageSetPart7Id.From(70));
        p7.Passages.Add(new ToeicPassagePart7(ToeicPassageSetPart7Id.From(70), 0, PassagePart7Type.Article, null, "P7 text"));
        p7.KnowledgeLinks.Add(new ToeicPart7Knowledge(KnowledgeTopicId.From(1)));
        db.ToeicPassageSetPart7s.Add(p7);

        await db.SaveChangesAsync();

        var result = await new ListToeicQuestionsByKnowledgeTopicQueryService(db).ListAsync(1, default);

        result.Select(r => r.Part).ShouldBe(["part1", "part2", "part3", "part4", "part5", "part6", "part7"]);
    }
}
