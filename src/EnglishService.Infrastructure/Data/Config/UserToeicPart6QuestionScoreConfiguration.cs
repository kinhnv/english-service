using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class UserToeicPart6QuestionScoreConfiguration : IEntityTypeConfiguration<UserToeicPart6QuestionScore>
{
    public void Configure(EntityTypeBuilder<UserToeicPart6QuestionScore> builder)
    {
        builder.HasKey(e => e.Id);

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

        builder.Property(e => e.ToeicQuestionPart6Id)
            .HasVogenConversion()
            .IsRequired();

        builder.HasOne<ToeicQuestionPart6>()
            .WithMany()
            .HasForeignKey(e => e.ToeicQuestionPart6Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.Score)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.ToeicQuestionPart6Id }).IsUnique();
    }
}
