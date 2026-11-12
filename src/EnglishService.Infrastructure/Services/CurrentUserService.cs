using Microsoft.AspNetCore.Http;
using EnglishService.Core.UserAggregate;
using EnglishService.Core.UserAggregate.Specifications;

namespace EnglishService.Infrastructure.Services;

/// <summary>Maps the Firebase uid claim to the user id replicated from MyAssistant.</summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor, IReadRepository<User> users) : ICurrentUserService
{
    private UserId? _cachedUserId;

    public async Task<UserId> GetCurrentUserIdAsync(CancellationToken ct = default)
    {
        if (_cachedUserId.HasValue)
            return _cachedUserId.Value;

        var firebaseUid = httpContextAccessor.HttpContext?.User
            .FindFirst(c => c.Type is "user_id" or "sub")?.Value;
        if (string.IsNullOrEmpty(firebaseUid))
            throw new UnauthorizedAccessException("FirebaseUid claim not found in the current user context.");

        // ponytail: users only appear here after MyAssistant publishes them (startup snapshot or first sign-in there);
        // add an on-demand fetch from MyAssistant if a brand-new account must work before that.
        var user = await users.FirstOrDefaultAsync(new UserByFirebaseUidSpec(firebaseUid), ct)
            ?? throw new UnauthorizedAccessException($"User {firebaseUid} is not synced from MyAssistant yet.");

        _cachedUserId = user.Id;
        return user.Id;
    }
}
