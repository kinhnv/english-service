using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Ids come from user-service (replica), never generated here.
        builder.Property(e => e.Id).HasVogenConversion().ValueGeneratedNever().IsRequired();
        builder.Property(e => e.FirebaseUid).HasMaxLength(128).IsRequired();
        builder.HasIndex(e => e.FirebaseUid).IsUnique();
        builder.Property(e => e.Email).HasMaxLength(256).IsRequired();
    }
}
