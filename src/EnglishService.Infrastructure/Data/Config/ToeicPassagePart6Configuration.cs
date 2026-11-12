using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPassagePart6Configuration : IEntityTypeConfiguration<ToeicPassagePart6>
{
  public void Configure(EntityTypeBuilder<ToeicPassagePart6> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPassagePart6, ToeicPassagePart6Id>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.PassageTitle)
      .HasMaxLength(200);

    builder.Property(e => e.PassageText)
      .HasColumnType("nvarchar(max)")
      .IsRequired();

    builder.Property(e => e.Explanation)
      .HasMaxLength(2000);

    builder.Property(e => e.IdempotencyKey)
      .HasMaxLength(64);

    builder.HasIndex(e => e.IdempotencyKey).IsUnique();

    builder.Property(e => e.CreatedAt).IsRequired();
    builder.Property(e => e.UpdatedAt).IsRequired();

    builder.HasMany(e => e.Questions)
      .WithOne(q => q.Passage)
      .HasForeignKey(q => q.ToeicPassagePart6Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.ToeicPart6Tags)
      .WithOne(t => t.Passage)
      .HasForeignKey(t => t.ToeicPassagePart6Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.KnowledgeLinks)
      .WithOne()
      .HasForeignKey(k => k.ToeicPassagePart6Id)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
