using EnglishService.Core.MediaAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class MediaFileConfiguration : IEntityTypeConfiguration<MediaFile>
{
  public void Configure(EntityTypeBuilder<MediaFile> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, MediaFile, MediaFileId>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.FileName)
      .HasMaxLength(260)
      .IsRequired();

    builder.Property(e => e.ContentType)
      .HasMaxLength(100)
      .IsRequired();

    builder.Property(e => e.Data)
      .IsRequired();

    builder.Property(e => e.CreatedAt).IsRequired();
  }
}
