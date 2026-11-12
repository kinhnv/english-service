using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart1TagConfiguration : IEntityTypeConfiguration<ToeicQuestionPart1Tag>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionPart1Tag> builder)
    {
        builder.ToTable("ToeicQuestionPart1Tag");
        builder.HasKey(t => new { t.ToeicQuestionPart1Id, t.TagId });

        builder.Property(t => t.ToeicQuestionPart1Id)
            .HasVogenConversion()
            .IsRequired();

        builder.Property(t => t.TagId)
            .HasVogenConversion()
            .IsRequired();

        builder.HasOne(t => t.Tag)
            .WithMany()
            .HasForeignKey(t => t.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
