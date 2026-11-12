using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart7AnswerConfiguration : IEntityTypeConfiguration<ToeicPart7Answer>
{
    public void Configure(EntityTypeBuilder<ToeicPart7Answer> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPart7Answer, ToeicPart7AnswerId>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicQuestionPart7Id)
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.Text)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.IsCorrect)
            .IsRequired();
    }
}
