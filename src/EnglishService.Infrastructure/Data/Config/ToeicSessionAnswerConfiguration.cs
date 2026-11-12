using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicSessionAnswerConfiguration : IEntityTypeConfiguration<ToeicSessionAnswer>
{
  public void Configure(EntityTypeBuilder<ToeicSessionAnswer> builder)
  {
    builder.Property(e => e.Id)
      .ValueGeneratedOnAdd();

    builder.Property(e => e.ToeicSessionId)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.ToeicQuestionPart5Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.SelectedAnswerId)
      .HasConversion(
        new ValueConverter<ToeicAnswerId?, int?>(
          v => v == null ? null : (int?)v.Value.Value,
          v => v == null ? null : ToeicAnswerId.From(v.Value)))
      .IsRequired(false);

    builder.Property(e => e.IsCorrect)
      .IsRequired();

    builder.HasOne(e => e.Session)
      .WithMany(s => s.Answers)
      .HasForeignKey(e => e.ToeicSessionId)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(e => e.Question)
      .WithMany()
      .HasForeignKey(e => e.ToeicQuestionPart5Id)
      .OnDelete(DeleteBehavior.Restrict);
  }
}
