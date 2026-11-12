using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class Part4QuizSessionAnswerConfiguration : IEntityTypeConfiguration<Part4QuizSessionAnswer>
{
  public void Configure(EntityTypeBuilder<Part4QuizSessionAnswer> builder)
  {
    builder.HasKey(e => e.Id);

    builder.Property(e => e.Id)
      .ValueGeneratedOnAdd();

    builder.Property(e => e.ToeicSessionId)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.ToeicQuestionPart4Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.SelectedAnswerId)
      .HasConversion(
        new ValueConverter<ToeicPart4AnswerId?, int?>(
          v => v == null ? null : (int?)v.Value.Value,
          v => v == null ? null : ToeicPart4AnswerId.From(v.Value)))
      .IsRequired(false);

    builder.Property(e => e.IsCorrect)
      .IsRequired();

    builder.HasOne(e => e.Question)
      .WithMany()
      .HasForeignKey(e => e.ToeicQuestionPart4Id)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne(e => e.SelectedAnswer)
      .WithMany()
      .HasForeignKey(e => e.SelectedAnswerId)
      .OnDelete(DeleteBehavior.NoAction);

    builder.HasOne<ToeicSession>()
      .WithMany(s => s.Part4Answers)
      .HasForeignKey(e => e.ToeicSessionId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
