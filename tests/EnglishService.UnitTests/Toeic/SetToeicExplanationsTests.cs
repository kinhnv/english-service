using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UnitTests.Toeic;

public class SetToeicExplanationsTests
{
    private static ToeicAnswerContent[] Answers => [.. Enumerable.Range(0, 4).Select(i => new ToeicAnswerContent($"a{i}", i == 0))];

    private static async Task<(AppDbContext Db, SetToeicExplanationsHandler Handler, ToeicItem Item)> Setup()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var item = ToeicItem.Create(ToeicPart.Part3, new ToeicContent(null, "talk", null, new ToeicFile("audio/mpeg", [1, 2, 3]), "old", [],
            [new("q1", "e1", Answers, null), new("q2", null, Answers, null), new("q3", "e3", Answers, null)])).Value;
        db.ToeicItems.Add(item);
        await db.SaveChangesAsync();
        return (db, new SetToeicExplanationsHandler(new EfRepository<ToeicItem>(db)), item);
    }

    [Fact]
    public async Task Sets_listed_explanations_and_keeps_everything_else()
    {
        var (db, handler, item) = await Setup();
        int id = item.Id.Value;

        var r = await handler.Handle(new SetToeicExplanationsCommand(ToeicPart.Part3,
            [new(id, null, "item why"), new(id, 1, "q2 why"), new(id, 2, " ")]), default);

        r.Value.ShouldBe(3);
        var stored = db.ToeicItems.Include(i => i.Questions).Single();
        stored.Explanation.ShouldBe("item why");
        stored.Questions.OrderBy(q => q.OrderIndex).Select(q => q.Explanation).ShouldBe(["e1", "q2 why", null]);
        stored.Audio.ShouldBe([1, 2, 3]);
        stored.Text.ShouldBe("talk");
    }

    [Fact]
    public async Task Rejects_unknown_item_or_position()
    {
        var (_, handler, item) = await Setup();
        int id = item.Id.Value;
        (await handler.Handle(new SetToeicExplanationsCommand(ToeicPart.Part3, [new(id + 100, 0, "x")]), default)).Status.ShouldBe(ResultStatus.Invalid);
        (await handler.Handle(new SetToeicExplanationsCommand(ToeicPart.Part4, [new(id, 0, "x")]), default)).Status.ShouldBe(ResultStatus.Invalid);
        (await handler.Handle(new SetToeicExplanationsCommand(ToeicPart.Part3, [new(id, 3, "x")]), default)).Status.ShouldBe(ResultStatus.Invalid);
    }
}
