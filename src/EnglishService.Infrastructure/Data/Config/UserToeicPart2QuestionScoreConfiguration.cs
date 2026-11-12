using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class UserToeicPart2QuestionScoreConfiguration : IEntityTypeConfiguration<UserToeicPart2QuestionScore>
{
    public void Configure(EntityTypeBuilder<UserToeicPart2QuestionScore> builder)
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

        builder.Property(e => e.ToeicQuestionPart2Id)
            .HasConversion(new ValueConverter<ToeicQuestionPart2Id, int>(
                v => v.Value,
                v => ToeicQuestionPart2Id.From(v)))
            .IsRequired();

        builder.HasOne<ToeicQuestionPart2>()
            .WithMany()
            .HasForeignKey(e => e.ToeicQuestionPart2Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.Score)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.ToeicQuestionPart2Id }).IsUnique();
    }
}
