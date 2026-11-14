using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.LearningAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class WordScoreConfiguration : IEntityTypeConfiguration<WordScore>
{
  public void Configure(EntityTypeBuilder<WordScore> builder)
  {
    builder.HasKey(e => new { e.UserId, e.WordId });
    builder.Property(e => e.WordId).HasVogenConversion().IsRequired();
    builder.HasOne<DictionaryWord>().WithMany().HasForeignKey(e => e.WordId).OnDelete(DeleteBehavior.Cascade);
  }
}

public class ScoreSyncBatchConfiguration : IEntityTypeConfiguration<ScoreSyncBatch>
{
  public void Configure(EntityTypeBuilder<ScoreSyncBatch> builder)
  {
    builder.HasKey(e => e.Id);
    builder.Property(e => e.Id).ValueGeneratedNever();
  }
}
