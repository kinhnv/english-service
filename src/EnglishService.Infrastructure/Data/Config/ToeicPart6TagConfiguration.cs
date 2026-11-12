using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart6TagConfiguration : IEntityTypeConfiguration<ToeicPart6Tag>
{
  public void Configure(EntityTypeBuilder<ToeicPart6Tag> builder)
  {
    builder.ToTable("ToeicPart6Tag");
    builder.HasKey(e => new { e.ToeicPassagePart6Id, e.TagId });

    builder.Property(e => e.ToeicPassagePart6Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.TagId)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne(e => e.Passage)
      .WithMany(p => p.ToeicPart6Tags)
      .HasForeignKey(e => e.ToeicPassagePart6Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(e => e.Tag)
      .WithMany()
      .HasForeignKey(e => e.TagId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
