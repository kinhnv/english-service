using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart2KnowledgeConfiguration : IEntityTypeConfiguration<ToeicPart2Knowledge>
{
    public void Configure(EntityTypeBuilder<ToeicPart2Knowledge> builder)
    {
        builder.ToTable("ToeicPart2Knowledge");
        builder.HasKey(e => new { e.ToeicQuestionPart2Id, e.KnowledgeTopicId });

        builder.Property(e => e.ToeicQuestionPart2Id)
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
