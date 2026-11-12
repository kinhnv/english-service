using System.Net.Http.Headers;
using System.Net.Http.Json;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;

namespace EnglishService.Infrastructure.Services;

public class UserServiceOptions
{
  public const string SectionName = "UserService";

  /// <summary>user-service base URL including its path base (cluster DNS).</summary>
  public string BaseUrl { get; set; } = "http://user-service-80.servers.svc.cluster.local/user-service";
}

public record UserServiceUser(int Id, string FirebaseUid, string Email);

public interface IUserServiceClient
{
  /// <summary>user-service's user for the token's Firebase account (created on first sign-in); null if it refused.</summary>
  Task<UserServiceUser?> GetMeAsync(string bearerToken, CancellationToken ct);
}

public class UserServiceClient(HttpClient http, IOptions<UserServiceOptions> options) : IUserServiceClient
{
  public const string ClientName = "user-service";

  public async Task<UserServiceUser?> GetMeAsync(string bearerToken, CancellationToken ct)
  {
    using var request = new HttpRequestMessage(HttpMethod.Get, $"{options.Value.BaseUrl.TrimEnd('/')}/api/users/me");
    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
    using var response = await http.SendAsync(request, ct);
    return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<UserServiceUser>(ct) : null;
  }
}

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
