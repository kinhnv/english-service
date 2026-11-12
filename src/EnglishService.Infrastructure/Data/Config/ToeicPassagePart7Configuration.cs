using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPassagePart7Configuration : IEntityTypeConfiguration<ToeicPassagePart7>
{
    public void Configure(EntityTypeBuilder<ToeicPassagePart7> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPassagePart7, ToeicPassagePart7Id>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.ToeicPassageSetPart7Id)
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.OrderIndex)
            .IsRequired();

        builder.Property(e => e.PassageType)
            .HasConversion(x => x.Value, x => PassagePart7Type.FromValue(x))
            .IsRequired();

        builder.Property(e => e.PassageTitle)
            .HasMaxLength(200);

        builder.Property(e => e.PassageText)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();
    }
}
