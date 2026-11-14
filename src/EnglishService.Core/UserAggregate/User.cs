namespace EnglishService.Core.UserAggregate;

/// <summary>
/// Read-only replica of user-service's users (only the columns this service needs), kept in sync from
/// Kafka topic <c>user-service.user</c>; ids are shared by every service.
/// </summary>
public class User : EntityBase<User, UserId>, IAggregateRoot
{
    public string FirebaseUid { get; private set; }
    public string Email { get; private set; }

    public User(UserId id, string firebaseUid, string email)
    {
        Id = id;
        FirebaseUid = firebaseUid;
        Email = email;
    }

    public void Update(string firebaseUid, string email)
    {
        FirebaseUid = firebaseUid;
        Email = email;
    }
}
