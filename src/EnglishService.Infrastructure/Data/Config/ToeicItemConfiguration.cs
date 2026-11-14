using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

/// <summary>Tables ToeicItems → ToeicItemPassages, ToeicItemQuestions → ToeicItemAnswers, ToeicItemTags, ToeicItemKnowledge.
/// Children are owned by the item (cascade delete) and reached only through it (field-backed navigations).</summary>
public class ToeicItemConfiguration : IEntityTypeConfiguration<ToeicItem>
{
  public void Configure(EntityTypeBuilder<ToeicItem> b)
  {
    b.ToTable("ToeicItems");
    b.Property(e => e.Id).HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicItem, ToeicItemId>>().HasVogenConversion().IsRequired();
    b.Property(e => e.Part).HasConversion(p => p.Value, v => ToeicPart.FromValue(v)).IsRequired();
    b.Property(e => e.Title).HasMaxLength(500);
    b.Property(e => e.Image); // varbinary(max): the part 1 photograph itself
    b.Property(e => e.ImageContentType).HasMaxLength(100);
    b.Property(e => e.Audio); // varbinary(max): the audio file itself
    b.Property(e => e.AudioContentType).HasMaxLength(100);
    b.Property(e => e.Explanation).HasMaxLength(4000);
    b.Property(e => e.IdempotencyKey).HasMaxLength(64).IsRequired();
    b.HasIndex(e => new { e.Part, e.IdempotencyKey }).IsUnique();

    b.HasMany(e => e.Passages).WithOne().HasForeignKey("ToeicItemId").OnDelete(DeleteBehavior.Cascade);
    b.HasMany(e => e.Questions).WithOne().HasForeignKey("ToeicItemId").OnDelete(DeleteBehavior.Cascade);
    b.HasMany(e => e.Tags).WithOne().HasForeignKey("ToeicItemId").OnDelete(DeleteBehavior.Cascade);
    b.HasMany(e => e.KnowledgeLinks).WithOne().HasForeignKey("ToeicItemId").OnDelete(DeleteBehavior.Cascade);
    foreach (var nav in new[] { nameof(ToeicItem.Passages), nameof(ToeicItem.Questions), nameof(ToeicItem.Tags), nameof(ToeicItem.KnowledgeLinks) })
      b.Navigation(nav).UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}

public class ToeicPassageConfiguration : IEntityTypeConfiguration<ToeicPassage>
{
  public void Configure(EntityTypeBuilder<ToeicPassage> b)
  {
    b.ToTable("ToeicItemPassages");
    b.Property(e => e.Id).HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicPassage, ToeicPassageId>>().HasVogenConversion().IsRequired();
    b.Property<ToeicItemId>("ToeicItemId").HasVogenConversion();
    b.Property(e => e.Type).HasConversion(t => t.Value, v => PassagePart7Type.FromValue(v)).IsRequired();
    b.Property(e => e.Title).HasMaxLength(500);
    b.Property(e => e.Text).IsRequired();
  }
}

public class ToeicQuestionConfiguration : IEntityTypeConfiguration<ToeicQuestion>
{
  public void Configure(EntityTypeBuilder<ToeicQuestion> b)
  {
    b.ToTable("ToeicItemQuestions");
    b.Property(e => e.Id).HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicQuestion, ToeicQuestionId>>().HasVogenConversion().IsRequired();
    b.Property<ToeicItemId>("ToeicItemId").HasVogenConversion();
    b.Property(e => e.Text).HasMaxLength(2000);
    b.Property(e => e.Explanation).HasMaxLength(4000);
    b.HasMany(e => e.Answers).WithOne().HasForeignKey("ToeicQuestionId").OnDelete(DeleteBehavior.Cascade);
    b.Navigation(e => e.Answers).UsePropertyAccessMode(PropertyAccessMode.Field);
    b.HasMany(e => e.Words).WithOne().HasForeignKey("ToeicQuestionId").OnDelete(DeleteBehavior.Cascade);
    b.Navigation(e => e.Words).UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}

public class ToeicAnswerConfiguration : IEntityTypeConfiguration<ToeicAnswer>
{
  public void Configure(EntityTypeBuilder<ToeicAnswer> b)
  {
    b.ToTable("ToeicItemAnswers");
    b.Property(e => e.Id).HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicAnswer, ToeicAnswerId>>().HasVogenConversion().IsRequired();
    b.Property<ToeicQuestionId>("ToeicQuestionId").HasVogenConversion();
    b.Property(e => e.Text).HasMaxLength(500).IsRequired();
  }
}

public class ToeicQuestionWordConfiguration : IEntityTypeConfiguration<ToeicQuestionWord>
{
  public void Configure(EntityTypeBuilder<ToeicQuestionWord> b)
  {
    b.ToTable("ToeicQuestionWords");
    b.Property<ToeicQuestionId>("ToeicQuestionId").HasVogenConversion();
    b.Property(e => e.DictionaryWordId).HasVogenConversion();
    b.HasKey("ToeicQuestionId", nameof(ToeicQuestionWord.DictionaryWordId));
    // A deleted word drops its links.
    b.HasOne(e => e.Word).WithMany().HasForeignKey(e => e.DictionaryWordId).OnDelete(DeleteBehavior.Cascade);
  }
}

public class ToeicItemTagConfiguration : IEntityTypeConfiguration<ToeicItemTag>
{
  public void Configure(EntityTypeBuilder<ToeicItemTag> b)
  {
    b.ToTable("ToeicItemTags");
    b.Property<ToeicItemId>("ToeicItemId").HasVogenConversion();
    b.Property(e => e.TagId).HasVogenConversion();
    b.HasKey("ToeicItemId", nameof(ToeicItemTag.TagId));
    b.HasOne(e => e.Tag).WithMany().HasForeignKey(e => e.TagId).OnDelete(DeleteBehavior.Cascade);
  }
}

public class ToeicItemKnowledgeConfiguration : IEntityTypeConfiguration<ToeicItemKnowledge>
{
  public void Configure(EntityTypeBuilder<ToeicItemKnowledge> b)
  {
    b.ToTable("ToeicItemKnowledge");
    b.Property<ToeicItemId>("ToeicItemId").HasVogenConversion();
    b.Property(e => e.KnowledgeTopicId).HasVogenConversion();
    b.HasKey("ToeicItemId", nameof(ToeicItemKnowledge.KnowledgeTopicId));
    // A deleted knowledge topic (Kafka tombstone) drops its links.
    b.HasOne(e => e.KnowledgeTopic).WithMany().HasForeignKey(e => e.KnowledgeTopicId).OnDelete(DeleteBehavior.Cascade);
  }
}
