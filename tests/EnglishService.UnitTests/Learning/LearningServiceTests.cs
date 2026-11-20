using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Services;
using EnglishService.UseCases.Learning;

namespace EnglishService.UnitTests.Learning;

public class LearningServiceTests
{
    [Fact]
    public async Task Sync_AddsDeltasPerUser_OncePerBatch_AndDropsUnknownWords()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var tag = new Tag("TOEIC 600");
        db.Tags.Add(tag);
        var agree = new DictionaryWord("agree", WordType.Verb, null, "đồng ý");
        db.DictionaryWords.Add(agree);
        await db.SaveChangesAsync();
        var agreement = new DictionaryWord("agreement", WordType.Noun, null, "hợp đồng");
        agreement.SetRootWord(agree.Id);
        agreement.AddTag(new DictionaryWordTag(agreement.Id, tag.Id));
        db.DictionaryWords.Add(agreement);
        await db.SaveChangesAsync();
        var service = new LearningService(db);
        int a = agree.Id.Value, b = agreement.Id.Value;

        var batch = Guid.NewGuid();
        var first = await service.SyncAsync(7, batch, [new(a, 1), new(a, 1), new(b, -1), new(999, 1)], [], [], default);
        first.Words.Select(w => (w.WordId, w.Score)).ShouldBe([(a, 2), (b, -1)]);
        first.Words.ShouldAllBe(w => w.UpdatedAt != null); // the PWA schedules reviews from it

        // Retry of the same batch (client lost the answer): nothing added twice.
        (await service.SyncAsync(7, batch, [new(a, 1), new(a, 1), new(b, -1)], [], [], default)).Words.ShouldBe(first.Words);

        // A second device's batch adds up; another user is separate.
        (await service.SyncAsync(7, Guid.NewGuid(), [new(a, -1)], [], [], default)).Words.Select(w => (w.WordId, w.Score)).ShouldBe([(a, 1), (b, -1)]);
        (await service.SyncAsync(8, Guid.NewGuid(), [], [], [], default)).Words.ShouldBeEmpty();

        var content = await service.GetContentAsync(default);
        content.Words.Single(w => w.Word == "agreement").ShouldBe(new LearningWordDto(b, "agreement", "Noun", null, "hợp đồng", a, ["TOEIC 600"]), new LearningWordComparer());
        db.ScoreSyncBatches.Count().ShouldBe(2); // plain reads (no deltas) store no batch
    }

    [Fact]
    public async Task Toeic_ReadingItemsInContent_AndQuestionScoresSyncOncePerBatch()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        ToeicAnswerContent[] Answers(int correct) => [.. Enumerable.Range(0, 4).Select(i => new ToeicAnswerContent($"a{i}", i == correct))];
        var word = new DictionaryWord("there", WordType.Adverb, null, "ở đó");
        db.DictionaryWords.Add(word);
        var test = new Tag("Test 01");
        db.Tags.Add(test);
        await db.SaveChangesAsync();
        var part5 = ToeicItem.Create(ToeicPart.Part5, new ToeicContent(null, null, null, null, "e",
            [], [new ToeicQuestionContent("He ___ there.", "qe", Answers(1), [word.Id.Value])])).Value;
        var part2 = ToeicItem.Create(ToeicPart.Part2, new ToeicContent(null, null, null, new ToeicFile("audio/mpeg", [1, 2, 3]), null,
            [], [new ToeicQuestionContent("Where?", null, [.. Answers(0).Take(3)], null)])).Value;
        part5.SetTags([test.Id]);
        db.ToeicItems.AddRange(part5, part2);
        await db.SaveChangesAsync();
        var service = new LearningService(db);

        var content = await service.GetContentAsync(default);
        content.Toeic.Select(i => (i.Part, i.HasAudio)).ShouldBe([(5, false), (2, true)]); // listening too, files by flag only
        var item = content.Toeic[0];
        item.Tags.ShouldBe(["Test 01"]); // the PWA groups a full test by its tags
        var q = item.Questions.ShouldHaveSingleItem();
        q.Text.ShouldBe("He ___ there.");
        q.Answers.Select(x => x.IsCorrect).ShouldBe([false, true, false, false]);
        q.WordIds.ShouldBe([word.Id.Value]); // new words to learn come from answered questions

        var batch = Guid.NewGuid();
        var scores = await service.SyncAsync(7, batch, [], [new(q.Id, -1), new(q.Id, -1), new(999, 1)], [], default);
        scores.Toeic.ShouldBe([new ToeicScoreDto(q.Id, -2)]);
        (await service.SyncAsync(7, batch, [], [new(q.Id, -1)], [], default)).Toeic.ShouldBe(scores.Toeic);
        (await service.SyncAsync(7, Guid.NewGuid(), [], [new(q.Id, 1)], [], default)).Toeic.ShouldBe([new ToeicScoreDto(q.Id, -1)]);
    }

    [Fact]
    public async Task WordMarks_InOrder_OncePerBatch_PerUser()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var word = new DictionaryWord("meeting", WordType.Noun, null, "cuộc họp");
        db.DictionaryWords.Add(word);
        await db.SaveChangesAsync();
        var service = new LearningService(db);
        int id = word.Id.Value;

        var batch = Guid.NewGuid();
        var first = await service.SyncAsync(7, batch, [], [],
            [new(id, "hard", true), new(id, "unknown", true), new(id, "unknown", false), new(id, "hard", true), new(999, "hard", true)], default);
        first.Marks.ShouldBe([new WordMarkDto(id, "hard")]);

        // A retried batch is not applied again (it would re-mark a word unmarked meanwhile on another device).
        await service.SyncAsync(7, Guid.NewGuid(), [], [], [new(id, "hard", false)], default);
        (await service.SyncAsync(7, batch, [], [], [new(id, "hard", true)], default)).Marks.ShouldBeEmpty();
        (await service.SyncAsync(8, Guid.NewGuid(), [], [], [], default)).Marks.ShouldBeEmpty();
    }

    private class LearningWordComparer : IEqualityComparer<LearningWordDto>
    {
        public bool Equals(LearningWordDto? x, LearningWordDto? y) =>
            x is not null && y is not null && x with { Tags = [] } == y with { Tags = [] } && x.Tags.SequenceEqual(y.Tags);
        public int GetHashCode(LearningWordDto obj) => obj.Id;
    }
}
