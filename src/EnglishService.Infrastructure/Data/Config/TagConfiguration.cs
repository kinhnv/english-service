using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
  public void Configure(EntityTypeBuilder<Tag> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, Tag, TagId>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.Name)
      .HasMaxLength(50)
      .IsRequired();

    builder.Property(e => e.CreatedAt).IsRequired();

    builder.HasIndex(e => e.Name).IsUnique();
  }
}
