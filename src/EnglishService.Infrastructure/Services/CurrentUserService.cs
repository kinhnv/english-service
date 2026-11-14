using Microsoft.AspNetCore.Http;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;

namespace EnglishService.Infrastructure.Services;

/// <summary>Header and claim names of the user the BFF resolved (see InternalUserAuthHandler).</summary>
public static class InternalUser
{
  public const string IdHeader = "X-User-Id";
  public const string FirebaseUidHeader = "X-User-Firebase-Uid";
  public const string EmailHeader = "X-User-Email";
  public const string IdClaim = "x_user_id";
  public const string FirebaseUidClaim = "user_id";
  public const string EmailClaim = "email";
}

/// <summary>
/// The shared user id comes from the BFF (resolved with user-service). If the Kafka replica has not seen the user yet
/// (or is stale), the row is filled from the same values so per-user rows can reference it.
/// </summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor, AppDbContext db) : ICurrentUserService
{
  private UserId? _cachedUserId;

  public async Task<UserId> GetCurrentUserIdAsync(CancellationToken ct = default)
  {
    if (_cachedUserId.HasValue)
      return _cachedUserId.Value;

    var user = httpContextAccessor.HttpContext?.User;
    var idValue = user?.FindFirst(InternalUser.IdClaim)?.Value;
    var firebaseUid = user?.FindFirst(InternalUser.FirebaseUidClaim)?.Value;
    var email = user?.FindFirst(InternalUser.EmailClaim)?.Value;
    if (!int.TryParse(idValue, out var id) || string.IsNullOrEmpty(firebaseUid) || string.IsNullOrEmpty(email))
      throw new UnauthorizedAccessException("No user in the request (X-User-* headers from the BFF).");

    var row = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == UserId.From(id), ct);
    if (row is null || row.FirebaseUid != firebaseUid || row.Email != email)
      await UserReplica.UpsertAsync(db, id, firebaseUid, email, ct);

    _cachedUserId = UserId.From(id);
    return _cachedUserId.Value;
  }
}
