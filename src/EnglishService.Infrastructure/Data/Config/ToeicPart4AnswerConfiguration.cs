using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart4AnswerConfiguration : IEntityTypeConfiguration<ToeicPart4Answer>
{
    public void Configure(EntityTypeBuilder<ToeicPart4Answer> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPart4Answer, ToeicPart4AnswerId>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicQuestionPart4Id)
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.Text)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.IsCorrect)
            .IsRequired();

        builder.HasOne(e => e.Question)
            .WithMany(q => q.Answers)
            .HasForeignKey(e => e.ToeicQuestionPart4Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
