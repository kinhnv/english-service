using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart6AnswerConfiguration : IEntityTypeConfiguration<ToeicPart6Answer>
{
    public void Configure(EntityTypeBuilder<ToeicPart6Answer> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPart6Answer, ToeicPart6AnswerId>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicQuestionPart6Id)
            .HasVogenConversion();

        builder.Property(e => e.Text)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.IsCorrect)
            .IsRequired();
    }
}
