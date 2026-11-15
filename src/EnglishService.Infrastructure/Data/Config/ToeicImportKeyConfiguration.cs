using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicImportKeyConfiguration : IEntityTypeConfiguration<ToeicImportKey>
{
  public void Configure(EntityTypeBuilder<ToeicImportKey> builder)
  {
    builder.HasKey(e => e.Id);
    builder.Property(e => e.KeyHash).HasMaxLength(64).IsRequired();
    builder.HasIndex(e => e.KeyHash).IsUnique();
  }
}
