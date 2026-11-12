using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class UserDictionaryWordScoreConfiguration : IEntityTypeConfiguration<UserDictionaryWordScore>
{
    public void Configure(EntityTypeBuilder<UserDictionaryWordScore> builder)
    {
        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.Property(e => e.UserId)
            .HasVogenConversion()
            .IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.DictionaryWordId)
            .HasVogenConversion()
            .IsRequired();

        builder.HasOne<DictionaryWord>()
            .WithMany()
            .HasForeignKey(e => e.DictionaryWordId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.Score)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.DictionaryWordId }).IsUnique();
    }
}
