namespace EnglishService.Core.UserAggregate;

/// <summary>
/// Read-only replica of MyAssistant's Users (only the columns this service needs), kept in sync from
/// Kafka topic <c>my-assistant.user</c>. Ids match MyAssistant's, so scores can be traced across services.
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
