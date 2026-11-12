using Microsoft.AspNetCore.Http;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;

namespace EnglishService.Infrastructure.Services;

/// <summary>
/// Maps the Firebase uid claim to the shared user id: from the local replica, else asks user-service
/// (forwarding the caller's token) and stores the answer in the replica.
/// </summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor, AppDbContext db, IUserServiceClient userService) : ICurrentUserService
{
    private UserId? _cachedUserId;

    public async Task<UserId> GetCurrentUserIdAsync(CancellationToken ct = default)
    {
        if (_cachedUserId.HasValue)
            return _cachedUserId.Value;

        var http = httpContextAccessor.HttpContext;
        var firebaseUid = http?.User.FindFirst(c => c.Type is "user_id" or "sub")?.Value;
        if (string.IsNullOrEmpty(firebaseUid))
            throw new UnauthorizedAccessException("FirebaseUid claim not found in the current user context.");

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.FirebaseUid == firebaseUid, ct);
        if (user is null)
        {
            var token = BearerToken(http!)
                ?? throw new UnauthorizedAccessException("No bearer token to resolve the user with user-service.");
            var remote = await userService.GetMeAsync(token, ct)
                ?? throw new UnauthorizedAccessException($"user-service did not resolve user {firebaseUid}.");
            user = await UserReplica.UpsertAsync(db, remote.Id, remote.FirebaseUid, remote.Email, ct);
        }

        _cachedUserId = user.Id;
        return user.Id;
    }

    /// <summary>Authorization header, or <c>?token=</c> (WebSocket).</summary>
    private static string? BearerToken(HttpContext http)
    {
        var header = http.Request.Headers["Authorization"].ToString();
        if (header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return header["Bearer ".Length..].Trim();
        var query = http.Request.Query["token"].ToString();
        return query.Length > 0 ? query : null;
    }
}
