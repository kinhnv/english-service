using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;

namespace EnglishService.Infrastructure.Services;

public static class UserReplica
{
  /// <summary>Insert or update the replica row with user-service's id (Kafka consumer and on-demand fill share it).</summary>
  public static async Task<User> UpsertAsync(AppDbContext db, int id, string firebaseUid, string email, CancellationToken ct)
  {
    var user = await db.Users.FindAsync([UserId.From(id)], ct);
    if (user is null) db.Users.Add(user = new User(UserId.From(id), firebaseUid, email));
    else user.Update(firebaseUid, email);
    await db.SaveChangesAsync(ct);
    return user;
  }
}
