using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace EnglishService.Web.Configurations;

/// <summary>
/// The service is internal (ClusterIP, no ingress): a BFF (one-portal-english-be, english-be) verifies the Firebase token and
/// sends the resolved user as <c>X-User-Id</c>, <c>X-User-Firebase-Uid</c>, <c>X-User-Email</c>. These headers are
/// trusted as-is — never expose this service publicly.
/// </summary>
public class InternalUserAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
  : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
  public const string Scheme = "InternalUser";

  protected override Task<AuthenticateResult> HandleAuthenticateAsync()
  {
    var h = Request.Headers;
    string id = h[InternalUser.IdHeader].ToString(), uid = h[InternalUser.FirebaseUidHeader].ToString(), email = h[InternalUser.EmailHeader].ToString();
    if (!int.TryParse(id, out var userId) || userId <= 0 || uid.Length == 0 || email.Length == 0)
      return Task.FromResult(AuthenticateResult.NoResult());

    var identity = new ClaimsIdentity(
      [new Claim(InternalUser.IdClaim, id), new Claim(InternalUser.FirebaseUidClaim, uid), new Claim(InternalUser.EmailClaim, email)], Scheme);
    return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme)));
  }
}

/// <summary>Header and claim names of the user the BFF resolved (verified Firebase token). The id keys the learning
/// app's word scores; everything else only needs proof that the call came through a BFF.</summary>
public static class InternalUser
{
  public const string IdHeader = "X-User-Id";
  public const string FirebaseUidHeader = "X-User-Firebase-Uid";
  public const string EmailHeader = "X-User-Email";
  public const string IdClaim = "x_user_id";
  public const string FirebaseUidClaim = "user_id";
  public const string EmailClaim = "email";
}
