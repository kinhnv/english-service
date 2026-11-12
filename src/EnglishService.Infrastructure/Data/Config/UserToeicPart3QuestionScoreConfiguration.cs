using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class UserToeicPart3QuestionScoreConfiguration : IEntityTypeConfiguration<UserToeicPart3QuestionScore>
{
    public void Configure(EntityTypeBuilder<UserToeicPart3QuestionScore> builder)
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

        builder.Property(e => e.ToeicQuestionPart3Id)
            .HasVogenConversion()
            .IsRequired();

        builder.HasOne<ToeicQuestionPart3>()
            .WithMany()
            .HasForeignKey(e => e.ToeicQuestionPart3Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.Score)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.ToeicQuestionPart3Id }).IsUnique();
    }
}
