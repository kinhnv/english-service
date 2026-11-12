using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart7KnowledgeConfiguration : IEntityTypeConfiguration<ToeicPart7Knowledge>
{
    public void Configure(EntityTypeBuilder<ToeicPart7Knowledge> builder)
    {
        builder.ToTable("ToeicPart7Knowledge");
        builder.HasKey(e => new { e.ToeicPassageSetPart7Id, e.KnowledgeTopicId });

        builder.Property(e => e.ToeicPassageSetPart7Id)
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
