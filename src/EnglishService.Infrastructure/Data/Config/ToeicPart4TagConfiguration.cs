using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicPart4TagConfiguration : IEntityTypeConfiguration<ToeicPart4Tag>
{
  public void Configure(EntityTypeBuilder<ToeicPart4Tag> builder)
  {
    builder.ToTable("ToeicPart4Tag");
    builder.HasKey(e => new { e.ToeicTalkPart4Id, e.TagId });

    builder.Property(e => e.ToeicTalkPart4Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.TagId)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne(e => e.Talk)
      .WithMany(t => t.ToeicPart4Tags)
      .HasForeignKey(e => e.ToeicTalkPart4Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(e => e.Tag)
      .WithMany()
      .HasForeignKey(e => e.TagId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
