using Microsoft.EntityFrameworkCore;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UnitTests.Toeic;

public class TagToeicItemsTests
{
    [Fact]
    public async Task Replaces_tags_of_listed_items_and_rejects_unknown_ones()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        Tag test = new("Test 01"), hiring = new("Hiring"), contracts = new("Contracts");
        db.Tags.AddRange(test, hiring, contracts);
        var answers = Enumerable.Range(0, 4).Select(i => new ToeicAnswerContent($"a{i}", i == 0)).ToList();
        var item = ToeicItem.Create(ToeicPart.Part5, new ToeicContent(null, null, null, null, null, [], [new("He ___.", null, answers, null)])).Value;
        item.SetTags([test.Id]);
        db.ToeicItems.Add(item);
        await db.SaveChangesAsync();
        var handler = new TagToeicItemsHandler(new EfRepository<ToeicItem>(db), new EfRepository<Tag>(db));
        int id = item.Id.Value;

        (await handler.Handle(new TagToeicItemsCommand(ToeicPart.Part5, [new(id, [test.Id.Value, hiring.Id.Value, contracts.Id.Value])]), default)).Value.ShouldBe(1);
        db.ToeicItems.Include(i => i.Tags).Single().Tags.Count.ShouldBe(3);

        (await handler.Handle(new TagToeicItemsCommand(ToeicPart.Part5, [new(id, [999])]), default)).Status.ShouldBe(ResultStatus.Invalid);
        (await handler.Handle(new TagToeicItemsCommand(ToeicPart.Part6, [new(id, [test.Id.Value])]), default)).Status.ShouldBe(ResultStatus.Invalid);
        db.ToeicItems.Include(i => i.Tags).Single().Tags.Count.ShouldBe(3); // rejected batches change nothing
    }
}
