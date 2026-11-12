using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart6KnowledgeConfiguration : IEntityTypeConfiguration<ToeicPart6Knowledge>
{
    public void Configure(EntityTypeBuilder<ToeicPart6Knowledge> builder)
    {
        builder.ToTable("ToeicPart6Knowledge");
        builder.HasKey(e => new { e.ToeicPassagePart6Id, e.KnowledgeTopicId });

        builder.Property(e => e.ToeicPassagePart6Id)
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
