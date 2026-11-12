using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart3KnowledgeConfiguration : IEntityTypeConfiguration<ToeicPart3Knowledge>
{
  public void Configure(EntityTypeBuilder<ToeicPart3Knowledge> builder)
  {
    builder.ToTable("ToeicPart3Knowledge");

    builder.HasKey(e => new { e.ToeicConversationPart3Id, e.KnowledgeTopicId });

    builder.Property(e => e.ToeicConversationPart3Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.KnowledgeTopicId)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne(e => e.KnowledgeTopic)
      .WithMany()
      .HasForeignKey(e => e.KnowledgeTopicId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
