using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart7TagConfiguration : IEntityTypeConfiguration<ToeicPart7Tag>
{
  public void Configure(EntityTypeBuilder<ToeicPart7Tag> builder)
  {
    builder.ToTable("ToeicPart7Tag");
    builder.HasKey(e => new { e.ToeicPassageSetPart7Id, e.TagId });

    builder.Property(e => e.ToeicPassageSetPart7Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.TagId)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne(e => e.Tag)
      .WithMany()
      .HasForeignKey(e => e.TagId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
