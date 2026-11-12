using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class DictionaryWordTagConfiguration : IEntityTypeConfiguration<DictionaryWordTag>
{
  public void Configure(EntityTypeBuilder<DictionaryWordTag> builder)
  {
    builder.HasKey(e => new { e.DictionaryWordId, e.TagId });

    builder.Property(e => e.DictionaryWordId)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.TagId)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne<DictionaryWord>()
      .WithMany(e => e.Tags)
      .HasForeignKey(e => e.DictionaryWordId)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(e => e.Tag)
      .WithMany()
      .HasForeignKey(e => e.TagId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
