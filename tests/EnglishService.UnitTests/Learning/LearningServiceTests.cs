using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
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
        var first = await service.SyncAsync(7, batch, [new(a, 1), new(a, 1), new(b, -1), new(999, 1)], default);
        first.ShouldBe([new WordScoreDto(a, 2), new WordScoreDto(b, -1)]);

        // Retry of the same batch (client lost the answer): nothing added twice.
        (await service.SyncAsync(7, batch, [new(a, 1), new(a, 1), new(b, -1)], default)).ShouldBe(first);

        // A second device's batch adds up; another user is separate.
        (await service.SyncAsync(7, Guid.NewGuid(), [new(a, -1)], default)).ShouldBe([new WordScoreDto(a, 1), new WordScoreDto(b, -1)]);
        (await service.SyncAsync(8, Guid.NewGuid(), [], default)).ShouldBeEmpty();

        var content = await service.GetContentAsync(default);
        content.Words.Single(w => w.Word == "agreement").ShouldBe(new LearningWordDto(b, "agreement", "Noun", null, "hợp đồng", a, ["TOEIC 600"]), new LearningWordComparer());
        db.ScoreSyncBatches.Count().ShouldBe(2); // plain reads (no deltas) store no batch
    }

    private class LearningWordComparer : IEqualityComparer<LearningWordDto>
    {
        public bool Equals(LearningWordDto? x, LearningWordDto? y) =>
            x is not null && y is not null && x with { Tags = [] } == y with { Tags = [] } && x.Tags.SequenceEqual(y.Tags);
        public int GetHashCode(LearningWordDto obj) => obj.Id;
    }
}
