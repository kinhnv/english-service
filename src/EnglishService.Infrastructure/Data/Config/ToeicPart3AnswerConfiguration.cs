using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart3AnswerConfiguration : IEntityTypeConfiguration<ToeicPart3Answer>
{
    public void Configure(EntityTypeBuilder<ToeicPart3Answer> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPart3Answer, ToeicPart3AnswerId>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicQuestionPart3Id)
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.Text)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.IsCorrect)
            .IsRequired();
    }
}
