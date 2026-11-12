using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class Part2QuizSessionAnswerConfiguration : IEntityTypeConfiguration<Part2QuizSessionAnswer>
{
  public void Configure(EntityTypeBuilder<Part2QuizSessionAnswer> builder)
  {
    builder.HasKey(e => e.Id);

    builder.Property(e => e.ToeicSessionId)
      .HasConversion(new ValueConverter<ToeicSessionId, int>(
        v => v.Value,
        v => ToeicSessionId.From(v)))
      .IsRequired();

    builder.Property(e => e.ToeicQuestionPart2Id)
      .HasConversion(new ValueConverter<ToeicQuestionPart2Id, int>(
        v => v.Value,
        v => ToeicQuestionPart2Id.From(v)))
      .IsRequired();

    builder.Property(e => e.SelectedAnswerId)
      .HasConversion(
        new ValueConverter<ToeicPart2AnswerId?, int?>(
          v => v == null ? null : (int?)v.Value.Value,
          v => v == null ? null : ToeicPart2AnswerId.From(v.Value)))
      .IsRequired(false);

    builder.Property(e => e.IsCorrect)
      .IsRequired();

    builder.HasOne(e => e.Question)
      .WithMany()
      .HasForeignKey(e => e.ToeicQuestionPart2Id)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne(e => e.SelectedAnswer)
      .WithMany()
      .HasForeignKey(e => e.SelectedAnswerId)
      .OnDelete(DeleteBehavior.SetNull);

    builder.HasOne<ToeicSession>()
      .WithMany(s => s.Part2Answers)
      .HasForeignKey(e => e.ToeicSessionId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
