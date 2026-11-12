using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionPart5TagConfiguration : IEntityTypeConfiguration<ToeicQuestionPart5Tag>
{
  public void Configure(EntityTypeBuilder<ToeicQuestionPart5Tag> builder)
  {
    builder.ToTable("ToeicQuestionPart5Tag");
    builder.HasKey(e => new { e.ToeicQuestionPart5Id, e.TagId });

    builder.Property(e => e.ToeicQuestionPart5Id)
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.TagId)
      .HasVogenConversion()
      .IsRequired();

    builder.HasOne(e => e.Question)
      .WithMany(q => q.ToeicQuestionPart5Tags)
      .HasForeignKey(e => e.ToeicQuestionPart5Id)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(e => e.Tag)
      .WithMany()
      .HasForeignKey(e => e.TagId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
