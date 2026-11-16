using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Services;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UnitTests.Toeic;

public class ToeicKnowledgeLinksTests
{
    [Fact]
    public async Task Sets_and_replaces_question_knowledge_and_the_learning_content_carries_it()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var answers = Enumerable.Range(0, 4).Select(i => new ToeicAnswerContent($"a{i}", i == 0)).ToList();
        var part6 = ToeicItem.Create(ToeicPart.Part6, new ToeicContent("t", "a _____ b _____ c _____", null, null, null, [],
            [new(null, null, answers, null), new(null, null, answers, null), new(null, null, answers, null)])).Value;
        db.ToeicItems.Add(part6);
        await db.SaveChangesAsync();
        var links = new ToeicKnowledgeLinks(db);
        int id = part6.Id.Value;

        (await links.SetAsync(ToeicPart.Part6, [new(id, 0, [12, 18, 12]), new(id, 2, [22])], default)).ShouldBe((2, (string?)null));
        // Replaces the listed question only.
        (await links.SetAsync(ToeicPart.Part6, [new(id, 0, [30])], default)).Updated.ShouldBe(1);

        var content = await new LearningService(db).GetContentAsync(default);
        content.Toeic.Single().Questions.Select(q => q.KnowledgeIds).ShouldBe([[30], [], [22]]);

        (await links.SetAsync(ToeicPart.Part6, [new(id, 3, [1])], default)).Error.ShouldNotBeNull();
        (await links.SetAsync(ToeicPart.Part5, [new(id, 0, [1])], default)).Error.ShouldNotBeNull(); // item of another part
        db.ToeicQuestionKnowledges.Count().ShouldBe(2); // rejected calls changed nothing
    }
}
