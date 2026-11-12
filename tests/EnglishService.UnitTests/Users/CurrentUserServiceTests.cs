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

    private static IHttpContextAccessor Accessor(string uid, string? bearer = "tok")
    {
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("user_id", uid)], "test")) };
        if (bearer is not null) http.Request.Headers["Authorization"] = $"Bearer {bearer}";
        return new HttpContextAccessor { HttpContext = http };
    }

    [Fact]
    public async Task ReplicatedUser_ResolvedLocally_WithoutCallingUserService()
    {
        var db = CreateDb();
        await UserReplica.UpsertAsync(db, 4, "uid-1", "a@x", default);
        var client = Substitute.For<IUserServiceClient>();

        var id = await new CurrentUserService(Accessor("uid-1"), db, client).GetCurrentUserIdAsync();

        id.ShouldBe(UserId.From(4));
        await client.DidNotReceiveWithAnyArgs().GetMeAsync(default!, default);
    }

    [Fact]
    public async Task UnknownUser_FetchedFromUserService_ForwardingToken_AndReplicated()
    {
        var db = CreateDb();
        var client = Substitute.For<IUserServiceClient>();
        client.GetMeAsync("tok", Arg.Any<CancellationToken>()).Returns(new UserServiceUser(9, "uid-2", "b@x"));

        var id = await new CurrentUserService(Accessor("uid-2"), db, client).GetCurrentUserIdAsync();

        id.ShouldBe(UserId.From(9));
        (await db.Users.SingleAsync()).Email.ShouldBe("b@x");
    }

    [Fact]
    public async Task UnknownUser_UserServiceRefuses_Throws()
    {
        var client = Substitute.For<IUserServiceClient>();
        client.GetMeAsync(default!, default).ReturnsForAnyArgs((UserServiceUser?)null);

        await Should.ThrowAsync<UnauthorizedAccessException>(
            new CurrentUserService(Accessor("uid-3"), CreateDb(), client).GetCurrentUserIdAsync());
    }

    [Fact]
    public async Task UserReplica_Upsert_UpdatesExistingRowById()
    {
        var db = CreateDb();
        await UserReplica.UpsertAsync(db, 5, "old", "a@x", default);
        await UserReplica.UpsertAsync(db, 5, "new", "a@x", default);

        (await db.Users.SingleAsync()).FirebaseUid.ShouldBe("new");
    }
}
