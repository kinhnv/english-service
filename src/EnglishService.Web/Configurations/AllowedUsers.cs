using System.Security.Claims;

namespace EnglishService.Web.Configurations;

/// <summary>
/// Who may use the API: any Firebase user with a verified email. New accounts are blocked in Firebase
/// (sign-up disabled), so this only keeps out existing unverified email/password accounts (ESP32 devices).
/// </summary>
public static class AllowedUsers
{
  public static bool IsAllowed(ClaimsPrincipal user) =>
    user.Identity?.IsAuthenticated == true
    && string.Equals(user.FindFirst("email_verified")?.Value, "true", StringComparison.OrdinalIgnoreCase);
}
