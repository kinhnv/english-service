using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Services;

namespace EnglishService.UnitTests.Users;

public class CurrentUserServiceTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static IHttpContextAccessor Accessor(params Claim[] claims) =>
        new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) } };

    private static IHttpContextAccessor User(int id, string uid, string email) => Accessor(
        new Claim(InternalUser.IdClaim, id.ToString()), new Claim(InternalUser.FirebaseUidClaim, uid), new Claim(InternalUser.EmailClaim, email));

    [Fact]
    public async Task ReplicatedUser_ResolvedFromBffClaims()
    {
        var db = CreateDb();
        await UserReplica.UpsertAsync(db, 4, "uid-1", "a@x", default);

        (await new CurrentUserService(User(4, "uid-1", "a@x"), db).GetCurrentUserIdAsync()).ShouldBe(UserId.From(4));
        (await db.Users.CountAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task UnknownUser_ReplicatedFromBffClaims()
    {
        var db = CreateDb();

        (await new CurrentUserService(User(9, "uid-2", "b@x"), db).GetCurrentUserIdAsync()).ShouldBe(UserId.From(9));
        (await db.Users.SingleAsync()).Email.ShouldBe("b@x");
    }

    [Fact]
    public async Task NoBffClaims_Throws() =>
        await Should.ThrowAsync<UnauthorizedAccessException>(
            new CurrentUserService(Accessor(new Claim(InternalUser.FirebaseUidClaim, "uid-3")), CreateDb()).GetCurrentUserIdAsync());

    [Fact]
    public async Task UserReplica_Upsert_UpdatesExistingRowById()
    {
        var db = CreateDb();
        await UserReplica.UpsertAsync(db, 5, "old", "a@x", default);
        await UserReplica.UpsertAsync(db, 5, "new", "a@x", default);

        (await db.Users.SingleAsync()).FirebaseUid.ShouldBe("new");
    }
}
