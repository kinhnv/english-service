namespace EnglishService.Core.UserAggregate;

public interface ICurrentUserService
{
    Task<UserId> GetCurrentUserIdAsync(CancellationToken ct = default);
}
