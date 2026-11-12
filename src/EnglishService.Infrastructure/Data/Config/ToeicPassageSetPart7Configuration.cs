using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPassageSetPart7Configuration : IEntityTypeConfiguration<ToeicPassageSetPart7>
{
    public void Configure(EntityTypeBuilder<ToeicPassageSetPart7> builder)
    {
      builder.Property(e => e.Id)
        .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPassageSetPart7, ToeicPassageSetPart7Id>>()
        .HasVogenConversion()
        .IsRequired();

      builder.Property(e => e.PassageCount)
        .IsRequired();

      builder.Property(e => e.Explanation)
        .HasMaxLength(2000);

      builder.Property(e => e.IdempotencyKey)
        .HasMaxLength(64);

      builder.HasIndex(e => e.IdempotencyKey).IsUnique();

      builder.Property(e => e.CreatedAt).IsRequired();
      builder.Property(e => e.UpdatedAt).IsRequired();

      builder.HasMany(e => e.Passages)
        .WithOne(p => p.PassageSet)
        .HasForeignKey(p => p.ToeicPassageSetPart7Id)
        .OnDelete(DeleteBehavior.Cascade);

      builder.HasMany(e => e.Questions)
        .WithOne(q => q.PassageSet)
        .HasForeignKey(q => q.ToeicPassageSetPart7Id)
        .OnDelete(DeleteBehavior.Cascade);

      builder.HasMany(e => e.ToeicPart7Tags)
        .WithOne()
        .HasForeignKey(t => t.ToeicPassageSetPart7Id)
        .OnDelete(DeleteBehavior.Cascade);

      builder.HasMany(e => e.KnowledgeLinks)
        .WithOne()
        .HasForeignKey(k => k.ToeicPassageSetPart7Id)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
