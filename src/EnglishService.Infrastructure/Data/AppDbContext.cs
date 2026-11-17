using Microsoft.EntityFrameworkCore.Diagnostics;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Core.LearningAggregate;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  // Replica (Kafka my-assistant.knowledge-topic): id + title only
  public DbSet<KnowledgeTopic> KnowledgeTopics => Set<KnowledgeTopic>();


  public DbSet<DictionaryWord> DictionaryWords => Set<DictionaryWord>();
  public DbSet<DictionaryWordTag> DictionaryWordTags => Set<DictionaryWordTag>();
  public DbSet<Tag> Tags => Set<Tag>();

  /// <summary>Per-user word and TOEIC question scores of the English learning PWA, and the sync batches already applied.</summary>
  public DbSet<WordScore> WordScores => Set<WordScore>();
  public DbSet<ToeicQuestionScore> ToeicQuestionScores => Set<ToeicQuestionScore>();
  public DbSet<ScoreSyncBatch> ScoreSyncBatches => Set<ScoreSyncBatch>();
  /// <summary>Personal tags ("hard" to hear / "unknown") each user put on dictionary words.</summary>
  public DbSet<WordMark> WordMarks => Set<WordMark>();

  /// <summary>TOEIC items of every part (questions, answers, passages, tag and knowledge links are owned by them).</summary>
  public DbSet<ToeicItem> ToeicItems => Set<ToeicItem>();
  // Children: only for the max+1 id generator (VogenIdValueGenerator); change them through ToeicItem.
  public DbSet<ToeicPassage> ToeicPassages => Set<ToeicPassage>();
  public DbSet<ToeicQuestion> ToeicQuestions => Set<ToeicQuestion>();
  public DbSet<ToeicAnswer> ToeicAnswers => Set<ToeicAnswer>();
  /// <summary>One-time keys for script imports (hash only, deleted when used).</summary>
  public DbSet<ToeicImportKey> ToeicImportKeys => Set<ToeicImportKey>();
  /// <summary>Question → knowledge-service lesson links (ids only, not replicated).</summary>
  public DbSet<ToeicQuestionKnowledge> ToeicQuestionKnowledges => Set<ToeicQuestionKnowledge>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
  }

  public override int SaveChanges() =>
        SaveChangesAsync().GetAwaiter().GetResult();
}
