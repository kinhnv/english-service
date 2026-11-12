using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicSessionTagConfiguration : IEntityTypeConfiguration<ToeicSessionTag>
{
  public void Configure(EntityTypeBuilder<ToeicSessionTag> builder)
  {
    builder.ToTable("ToeicSessionTag");
    builder.HasKey(e => new { e.ToeicSessionId, e.TagId });

    builder.Property(e => e.ToeicSessionId)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.TagId)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne(e => e.Session)
      .WithMany(s => s.ToeicSessionTags)
      .HasForeignKey(e => e.ToeicSessionId)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(e => e.Tag)
      .WithMany()
      .HasForeignKey(e => e.TagId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
