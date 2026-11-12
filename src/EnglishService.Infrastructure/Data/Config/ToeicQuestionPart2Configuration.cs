using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart2Configuration : IEntityTypeConfiguration<ToeicQuestionPart2>
{
  public void Configure(EntityTypeBuilder<ToeicQuestionPart2> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicQuestionPart2, ToeicQuestionPart2Id>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.AudioUrl)
      .HasMaxLength(500)
      .IsRequired();

    builder.Property(e => e.Explanation)
      .HasMaxLength(2000);

    builder.Property(e => e.IdempotencyKey)
      .HasMaxLength(64);

    builder.HasIndex(e => e.IdempotencyKey).IsUnique();

    builder.Property(e => e.CreatedAt).IsRequired();
    builder.Property(e => e.UpdatedAt).IsRequired();

    builder.HasMany(e => e.Answers)
      .WithOne()
      .HasForeignKey(a => a.ToeicQuestionPart2Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.KnowledgeLinks)
      .WithOne()
      .HasForeignKey(k => k.ToeicQuestionPart2Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.ToeicQuestionPart2Tags)
      .WithOne()
      .HasForeignKey(t => t.ToeicQuestionPart2Id)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
