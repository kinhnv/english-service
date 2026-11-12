using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart1AnswerConfiguration : IEntityTypeConfiguration<ToeicPart1Answer>
{
  public void Configure(EntityTypeBuilder<ToeicPart1Answer> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPart1Answer, ToeicPart1AnswerId>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.ToeicQuestionPart1Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.Text)
      .HasMaxLength(500)
      .IsRequired();

    builder.Property(e => e.IsCorrect)
      .IsRequired();

    builder.HasOne<ToeicQuestionPart1>()
      .WithMany(q => q.Answers)
      .HasForeignKey(e => e.ToeicQuestionPart1Id)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
