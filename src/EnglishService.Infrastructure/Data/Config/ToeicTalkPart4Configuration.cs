using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicTalkPart4Configuration : IEntityTypeConfiguration<ToeicTalkPart4>
{
  public void Configure(EntityTypeBuilder<ToeicTalkPart4> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicTalkPart4, ToeicTalkPart4Id>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.AudioUrl)
      .HasMaxLength(500);

    builder.Property(e => e.TalkText)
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
      .WithOne(q => q.Talk)
      .HasForeignKey(q => q.ToeicTalkPart4Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.ToeicPart4Tags)
      .WithOne(t => t.Talk)
      .HasForeignKey(t => t.ToeicTalkPart4Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.KnowledgeLinks)
      .WithOne()
      .HasForeignKey(k => k.ToeicTalkPart4Id)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
