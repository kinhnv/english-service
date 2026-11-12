using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class UserToeicPart1QuestionScoreConfiguration : IEntityTypeConfiguration<UserToeicPart1QuestionScore>
{
    public void Configure(EntityTypeBuilder<UserToeicPart1QuestionScore> builder)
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

        builder.Property(e => e.ToeicQuestionPart1Id)
            .HasVogenConversion()
            .IsRequired();

        builder.HasOne<ToeicQuestionPart1>()
            .WithMany()
            .HasForeignKey(e => e.ToeicQuestionPart1Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.Score)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.ToeicQuestionPart1Id }).IsUnique();
    }
}
