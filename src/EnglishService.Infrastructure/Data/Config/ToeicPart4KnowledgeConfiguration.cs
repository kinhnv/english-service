using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart4KnowledgeConfiguration : IEntityTypeConfiguration<ToeicPart4Knowledge>
{
    public void Configure(EntityTypeBuilder<ToeicPart4Knowledge> builder)
    {
        builder.ToTable("ToeicPart4Knowledge");
        builder.HasKey(e => new { e.ToeicTalkPart4Id, e.KnowledgeTopicId });

        builder.Property(e => e.ToeicTalkPart4Id)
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
