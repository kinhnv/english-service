using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Services;

namespace EnglishService.UnitTests.Toeic;

public class ToeicImportKeysTests
{
    // SQLite, not InMemory: the key relies on a real transaction and ExecuteDelete.
    private static AppDbContext Db()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options);
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public async Task Key_WorksOnce_ForItsPart_AndOnlyTheHashIsStored()
    {
        var db = Db();
        var keys = new ToeicImportKeys(db);
        var (key, expiresAt) = await keys.CreateAsync(ToeicPart.Part3, default);

        key.Length.ShouldBeGreaterThan(40);
        expiresAt.ShouldBeGreaterThan(DateTime.UtcNow.AddHours(7));
        db.ToeicImportKeys.Single().KeyHash.ShouldBe(ToeicImportKeys.Hash(key));
        db.ToeicImportKeys.Single().KeyHash.ShouldNotContain(key);

        (await keys.UseOnceAsync(key, part => Task.FromResult((part.Name, true)), default)).ShouldBe("Part3");
        (await keys.UseOnceAsync(key, part => Task.FromResult((part.Name, true)), default)).ShouldBeNull();
        db.ToeicImportKeys.Count().ShouldBe(0);
    }

    [Fact]
    public async Task RejectedWork_RollsBack_AndKeepsTheKey()
    {
        var db = Db();
        var keys = new ToeicImportKeys(db);
        var (key, _) = await keys.CreateAsync(ToeicPart.Part1, default);

        var rejected = await keys.UseOnceAsync(key, async _ =>
        {
            db.Tags.Add(new Tag("written then rolled back"));
            await db.SaveChangesAsync();
            return ("422", false);
        }, default);
        rejected.ShouldBe("422");
        db.ChangeTracker.Clear();
        db.Tags.Count().ShouldBe(0);
        db.ToeicImportKeys.Count().ShouldBe(1);

        (await keys.UseOnceAsync(key, _ => Task.FromResult(("ok", true)), default)).ShouldBe("ok");
    }

    [Fact]
    public async Task UnknownOrEmptyKey_IsRejected()
    {
        var keys = new ToeicImportKeys(Db());
        await keys.CreateAsync(ToeicPart.Part5, default);
        (await keys.UseOnceAsync("not-a-key", _ => Task.FromResult(("x", true)), default)).ShouldBeNull();
        (await keys.UseOnceAsync("", _ => Task.FromResult(("x", true)), default)).ShouldBeNull();
    }
}
