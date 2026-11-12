using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart5KnowledgeConfiguration : IEntityTypeConfiguration<ToeicQuestionPart5Knowledge>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionPart5Knowledge> builder)
    {
        builder.ToTable("ToeicQuestionPart5Knowledge");
        builder.HasKey(e => new { e.ToeicQuestionPart5Id, e.KnowledgeTopicId });

        builder.Property(e => e.ToeicQuestionPart5Id)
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
