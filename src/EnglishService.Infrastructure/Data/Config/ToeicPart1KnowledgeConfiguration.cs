using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart1KnowledgeConfiguration : IEntityTypeConfiguration<ToeicPart1Knowledge>
{
    public void Configure(EntityTypeBuilder<ToeicPart1Knowledge> builder)
    {
        builder.ToTable("ToeicPart1Knowledge");
        builder.HasKey(e => new { e.ToeicQuestionPart1Id, e.KnowledgeTopicId });

        builder.Property(e => e.ToeicQuestionPart1Id)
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
