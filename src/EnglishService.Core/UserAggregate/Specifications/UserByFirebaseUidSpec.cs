namespace EnglishService.Core.UserAggregate.Specifications;

public class UserByFirebaseUidSpec : SingleResultSpecification<User>
{
    public UserByFirebaseUidSpec(string firebaseUid)
    {
        Query.Where(u => u.FirebaseUid == firebaseUid);
    }
}
