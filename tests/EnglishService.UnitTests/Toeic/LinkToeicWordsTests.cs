using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UnitTests.Toeic;

public class LinkToeicWordsTests
{
    private static ToeicAnswerContent[] Answers => [.. Enumerable.Range(0, 4).Select(i => new ToeicAnswerContent($"a{i}", i == 0))];

    private static async Task<(AppDbContext Db, LinkToeicWordsHandler Handler, ToeicItem Item, DictionaryWord[] Words)> Setup()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var words = new[] { new DictionaryWord("office", WordType.Noun, null, "văn phòng"), new DictionaryWord("relocate", WordType.Verb, null, "di dời") };
        db.DictionaryWords.AddRange(words);
        var item = ToeicItem.Create(ToeicPart.Part3, new ToeicContent(null, "talk", null, new ToeicFile("audio/mpeg", [1, 2, 3]), null, [],
            [new("q1", null, Answers, null), new("q2", null, Answers, null), new("q3", null, Answers, null)])).Value;
        db.ToeicItems.Add(item);
        await db.SaveChangesAsync();
        return (db, new LinkToeicWordsHandler(new EfRepository<ToeicItem>(db), new EfRepository<DictionaryWord>(db)), item, words);
    }

    [Fact]
    public async Task Sets_words_of_listed_questions_and_keeps_everything_else()
    {
        var (db, handler, item, words) = await Setup();
        int office = words[0].Id.Value, relocate = words[1].Id.Value;

        var r = await handler.Handle(new LinkToeicWordsCommand(ToeicPart.Part3,
            [new(item.Id.Value, 0, [office, relocate]), new(item.Id.Value, 2, [relocate])]), default);

        r.Value.ShouldBe(2);
        var stored = db.ToeicItems.Include(i => i.Questions).ThenInclude(q => q.Words).Single();
        stored.Questions.Select(q => q.Words.Select(w => w.DictionaryWordId.Value).OrderBy(x => x).ToArray())
            .ShouldBe([new[] { office, relocate }.Order().ToArray(), [], [relocate]]);
        stored.Audio.ShouldBe([1, 2, 3]); // files and text untouched
        stored.Text.ShouldBe("talk");

        // Replaces, not appends.
        (await handler.Handle(new LinkToeicWordsCommand(ToeicPart.Part3, [new(item.Id.Value, 0, [])]), default)).IsSuccess.ShouldBeTrue();
        db.ToeicItems.Include(i => i.Questions).ThenInclude(q => q.Words).Single().Questions[0].Words.ShouldBeEmpty();
    }

    [Fact]
    public async Task Rejects_unknown_word_item_or_position()
    {
        var (_, handler, item, words) = await Setup();
        int id = item.Id.Value, w = words[0].Id.Value;
        (await handler.Handle(new LinkToeicWordsCommand(ToeicPart.Part3, [new(id, 0, [999])]), default)).Status.ShouldBe(ResultStatus.Invalid);
        (await handler.Handle(new LinkToeicWordsCommand(ToeicPart.Part3, [new(id + 100, 0, [w])]), default)).Status.ShouldBe(ResultStatus.Invalid);
        (await handler.Handle(new LinkToeicWordsCommand(ToeicPart.Part4, [new(id, 0, [w])]), default)).Status.ShouldBe(ResultStatus.Invalid); // wrong part
        (await handler.Handle(new LinkToeicWordsCommand(ToeicPart.Part3, [new(id, 3, [w])]), default)).Status.ShouldBe(ResultStatus.Invalid);
    }
}
