using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class UserToeicQuestionScoreConfiguration : IEntityTypeConfiguration<UserToeicQuestionScore>
{
    public void Configure(EntityTypeBuilder<UserToeicQuestionScore> builder)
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

        builder.Property(e => e.ToeicQuestionPart5Id)
            .HasVogenConversion()
            .IsRequired();

        builder.HasOne<ToeicQuestionPart5>()
            .WithMany()
            .HasForeignKey(e => e.ToeicQuestionPart5Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.Score)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.ToeicQuestionPart5Id }).IsUnique();
    }
}
