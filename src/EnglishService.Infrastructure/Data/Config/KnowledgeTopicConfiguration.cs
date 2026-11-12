using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class KnowledgeTopicConfiguration : IEntityTypeConfiguration<KnowledgeTopic>
{
    public void Configure(EntityTypeBuilder<KnowledgeTopic> builder)
    {
        // Ids come from MyAssistant (replica), never generated here.
        builder.Property(e => e.Id).HasVogenConversion().ValueGeneratedNever().IsRequired();
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
    }
}
