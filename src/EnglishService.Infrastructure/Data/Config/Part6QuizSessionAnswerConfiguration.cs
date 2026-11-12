using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class Part6QuizSessionAnswerConfiguration : IEntityTypeConfiguration<Part6QuizSessionAnswer>
{
  public void Configure(EntityTypeBuilder<Part6QuizSessionAnswer> builder)
  {
    builder.HasKey(e => e.Id);

    builder.Property(e => e.ToeicSessionId)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.ToeicQuestionPart6Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.SelectedAnswerId)
      .HasConversion(
        new ValueConverter<ToeicPart6AnswerId?, int?>(
          v => v == null ? null : (int?)v.Value.Value,
          v => v == null ? null : ToeicPart6AnswerId.From(v.Value)))
      .IsRequired(false);

    builder.Property(e => e.IsCorrect)
      .IsRequired();

    builder.HasOne(e => e.Question)
      .WithMany()
      .HasForeignKey(e => e.ToeicQuestionPart6Id)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne(e => e.SelectedAnswer)
      .WithMany()
      .HasForeignKey(e => e.SelectedAnswerId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne<ToeicSession>()
      .WithMany(s => s.Part6Answers)
      .HasForeignKey(e => e.ToeicSessionId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
