using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart5Configuration : IEntityTypeConfiguration<ToeicQuestionPart5>
{
  public void Configure(EntityTypeBuilder<ToeicQuestionPart5> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicQuestionPart5, ToeicQuestionPart5Id>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.Text)
      .HasMaxLength(2000)
      .IsRequired();

    builder.Property(e => e.Explanation)
      .HasMaxLength(2000)
      .IsRequired(false);

    builder.Property(e => e.IdempotencyKey)
      .HasMaxLength(64);

    builder.HasIndex(e => e.IdempotencyKey).IsUnique();

    builder.Property(e => e.CreatedAt).IsRequired();

    builder.Property(e => e.UpdatedAt).IsRequired();

    builder.HasMany(e => e.KnowledgeLinks)
      .WithOne()
      .HasForeignKey(k => k.ToeicQuestionPart5Id)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
