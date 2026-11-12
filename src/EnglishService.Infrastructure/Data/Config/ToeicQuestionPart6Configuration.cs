using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart6Configuration : IEntityTypeConfiguration<ToeicQuestionPart6>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionPart6> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicQuestionPart6, ToeicQuestionPart6Id>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicPassagePart6Id)
            .HasVogenConversion();

        builder.Property(e => e.OrderIndex)
            .IsRequired();

        builder.Property(e => e.Explanation)
            .HasMaxLength(2000);

        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();

        builder.HasMany(e => e.Answers)
            .WithOne()
            .HasForeignKey(a => a.ToeicQuestionPart6Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
