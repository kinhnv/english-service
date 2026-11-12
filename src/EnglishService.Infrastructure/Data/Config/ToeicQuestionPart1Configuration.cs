using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart1Configuration : IEntityTypeConfiguration<ToeicQuestionPart1>
{
  public void Configure(EntityTypeBuilder<ToeicQuestionPart1> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicQuestionPart1, ToeicQuestionPart1Id>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.ImageUrl)
      .HasMaxLength(500)
      .IsRequired();

    builder.Property(e => e.AudioUrl)
      .HasMaxLength(500);

    builder.Property(e => e.Explanation)
      .HasMaxLength(2000);

    builder.Property(e => e.IdempotencyKey)
      .HasMaxLength(64);

    builder.HasIndex(e => e.IdempotencyKey).IsUnique();

    builder.Property(e => e.CreatedAt).IsRequired();
    builder.Property(e => e.UpdatedAt).IsRequired();

    builder.HasMany(e => e.KnowledgeLinks)
      .WithOne()
      .HasForeignKey(k => k.ToeicQuestionPart1Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.Answers)
      .WithOne()
      .HasForeignKey(a => a.ToeicQuestionPart1Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.ToeicQuestionPart1Tags)
      .WithOne()
      .HasForeignKey(t => t.ToeicQuestionPart1Id)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
