using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart2AnswerConfiguration : IEntityTypeConfiguration<ToeicPart2Answer>
{
  public void Configure(EntityTypeBuilder<ToeicPart2Answer> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPart2Answer, ToeicPart2AnswerId>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.ToeicQuestionPart2Id)
      .HasConversion(new ValueConverter<ToeicQuestionPart2Id, int>(
        v => v.Value,
        v => ToeicQuestionPart2Id.From(v)))
      .IsRequired();

    builder.Property(e => e.Text)
      .HasMaxLength(500)
      .IsRequired();

    builder.Property(e => e.IsCorrect)
      .IsRequired();

    builder.HasOne<ToeicQuestionPart2>()
      .WithMany(q => q.Answers)
      .HasForeignKey(e => e.ToeicQuestionPart2Id)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
