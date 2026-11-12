using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class DictionaryWordConfiguration : IEntityTypeConfiguration<DictionaryWord>
{
  public void Configure(EntityTypeBuilder<DictionaryWord> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, DictionaryWord, DictionaryWordId>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.Word)
      .HasMaxLength(100)
      .IsRequired();

    builder.Property(e => e.WordType)
      .HasConversion(x => x.Value, x => WordType.FromValue(x))
      .IsRequired();

    builder.Property(e => e.Pronunciation)
      .HasMaxLength(100)
      .IsRequired(false);

    builder.Property(e => e.VietnameseMeaning)
      .HasMaxLength(500)
      .IsRequired();

    builder.Property(e => e.RootWordId)
      .HasConversion(
        v => v == null ? (int?)null : v.Value.Value,
        v => v == null ? (DictionaryWordId?)null : DictionaryWordId.From(v.Value))
      .IsRequired(false);

    builder.HasOne(e => e.RootWord)
      .WithMany(e => e.DerivedWords)
      .HasForeignKey(e => e.RootWordId)
      .OnDelete(DeleteBehavior.NoAction);

    builder.HasIndex(e => new { e.Word, e.WordType }).IsUnique();
  }
}
