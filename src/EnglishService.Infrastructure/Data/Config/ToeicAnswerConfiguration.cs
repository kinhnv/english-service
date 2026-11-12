using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicAnswerConfiguration : IEntityTypeConfiguration<ToeicAnswer>
{
  public void Configure(EntityTypeBuilder<ToeicAnswer> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicAnswer, ToeicAnswerId>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.ToeicQuestionPart5Id)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne<ToeicQuestionPart5>()
      .WithMany(q => q.Answers)
      .HasForeignKey(a => a.ToeicQuestionPart5Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.Property(e => e.Text)
      .HasMaxLength(500)
      .IsRequired();

    builder.Property(e => e.IsCorrect)
      .IsRequired();
  }
}
