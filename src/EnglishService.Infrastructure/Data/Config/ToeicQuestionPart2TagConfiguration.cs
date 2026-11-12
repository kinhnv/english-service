using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart2TagConfiguration : IEntityTypeConfiguration<ToeicQuestionPart2Tag>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionPart2Tag> builder)
    {
        builder.ToTable("ToeicQuestionPart2Tag");
        builder.HasKey(t => new { t.ToeicQuestionPart2Id, t.TagId });

        builder.Property(t => t.ToeicQuestionPart2Id)
            .HasConversion(new ValueConverter<ToeicQuestionPart2Id, int>(
                v => v.Value,
                v => ToeicQuestionPart2Id.From(v)))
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
