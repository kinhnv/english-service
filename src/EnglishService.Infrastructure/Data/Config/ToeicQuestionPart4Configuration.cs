using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart4Configuration : IEntityTypeConfiguration<ToeicQuestionPart4>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionPart4> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicQuestionPart4, ToeicQuestionPart4Id>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicTalkPart4Id)
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.OrderIndex)
            .IsRequired();

        builder.Property(e => e.QuestionText)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.Explanation)
            .HasMaxLength(2000);

        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();

        builder.HasMany(e => e.Answers)
            .WithOne(a => a.Question)
            .HasForeignKey(a => a.ToeicQuestionPart4Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
