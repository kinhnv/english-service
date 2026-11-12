using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicConversationPart3Configuration : IEntityTypeConfiguration<ToeicConversationPart3>
{
  public void Configure(EntityTypeBuilder<ToeicConversationPart3> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicConversationPart3, ToeicConversationPart3Id>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.AudioUrl)
      .HasMaxLength(500);

    builder.Property(e => e.ConversationText)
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
      .WithOne(q => q.Conversation)
      .HasForeignKey(q => q.ToeicConversationPart3Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.ToeicPart3Tags)
      .WithOne(t => t.Conversation)
      .HasForeignKey(t => t.ToeicConversationPart3Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.KnowledgeLinks)
      .WithOne()
      .HasForeignKey(k => k.ToeicConversationPart3Id)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
