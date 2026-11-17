using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.LearningAggregate;
using EnglishService.Core.ToeicAggregate;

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

public class ToeicQuestionScoreConfiguration : IEntityTypeConfiguration<ToeicQuestionScore>
{
  public void Configure(EntityTypeBuilder<ToeicQuestionScore> builder)
  {
    builder.HasKey(e => new { e.UserId, e.QuestionId });
    builder.Property(e => e.QuestionId).HasVogenConversion().IsRequired();
    builder.HasOne<ToeicQuestion>().WithMany().HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.Cascade);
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

public class ToeicHardLineConfiguration : IEntityTypeConfiguration<ToeicHardLine>
{
  public void Configure(EntityTypeBuilder<ToeicHardLine> builder)
  {
    builder.HasKey(e => e.Id);
    builder.Property(e => e.ItemId).HasVogenConversion().IsRequired();
    builder.Property(e => e.Line).HasMaxLength(ToeicHardLine.MaxLength).IsRequired();
    builder.HasIndex(e => new { e.UserId, e.ItemId });
    builder.HasOne<ToeicItem>().WithMany().HasForeignKey(e => e.ItemId).OnDelete(DeleteBehavior.Cascade);
  }
}
