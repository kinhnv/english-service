using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart3Configuration : IEntityTypeConfiguration<ToeicQuestionPart3>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionPart3> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicQuestionPart3, ToeicQuestionPart3Id>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicConversationPart3Id)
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
            .HasForeignKey(a => a.ToeicQuestionPart3Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
