using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart3TagConfiguration : IEntityTypeConfiguration<ToeicPart3Tag>
{
  public void Configure(EntityTypeBuilder<ToeicPart3Tag> builder)
  {
    builder.ToTable("ToeicPart3Tag");
    builder.HasKey(e => new { e.ToeicConversationPart3Id, e.TagId });

    builder.Property(e => e.ToeicConversationPart3Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.TagId)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne(e => e.Conversation)
      .WithMany(c => c.ToeicPart3Tags)
      .HasForeignKey(e => e.ToeicConversationPart3Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(e => e.Tag)
      .WithMany()
      .HasForeignKey(e => e.TagId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
