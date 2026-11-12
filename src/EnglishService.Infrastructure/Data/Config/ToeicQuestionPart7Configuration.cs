using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart7Configuration : IEntityTypeConfiguration<ToeicQuestionPart7>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionPart7> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicQuestionPart7, ToeicQuestionPart7Id>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicPassageSetPart7Id)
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
            .HasForeignKey(a => a.ToeicQuestionPart7Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
