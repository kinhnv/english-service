using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class Part1ToeicSessionAnswerConfiguration : IEntityTypeConfiguration<Part1ToeicSessionAnswer>
{
  public void Configure(EntityTypeBuilder<Part1ToeicSessionAnswer> builder)
  {
    builder.HasKey(e => e.Id);

    builder.Property(e => e.ToeicSessionId)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.ToeicQuestionPart1Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.SelectedAnswerId)
      .HasConversion(
        new ValueConverter<ToeicPart1AnswerId?, int?>(
          v => v == null ? null : (int?)v.Value.Value,
          v => v == null ? null : ToeicPart1AnswerId.From(v.Value)))
      .IsRequired(false);

    builder.Property(e => e.IsCorrect)
      .IsRequired();

    builder.HasOne(e => e.Question)
      .WithMany()
      .HasForeignKey(e => e.ToeicQuestionPart1Id)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne(e => e.SelectedAnswer)
      .WithMany()
      .HasForeignKey(e => e.SelectedAnswerId)
      .OnDelete(DeleteBehavior.SetNull);

    builder.HasOne<ToeicSession>()
      .WithMany(s => s.Part1Answers)
      .HasForeignKey(e => e.ToeicSessionId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
