using Microsoft.EntityFrameworkCore.Diagnostics;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Core.MediaAggregate;
using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  // Replica (Kafka my-assistant.knowledge-topic): id + title only
  public DbSet<KnowledgeTopic> KnowledgeTopics => Set<KnowledgeTopic>();

  /// <summary>TOEIC images (part 1) and audio (parts 1–4), served at /api/media/{id}.</summary>
  public DbSet<MediaFile> MediaFiles => Set<MediaFile>();

  public DbSet<DictionaryWord> DictionaryWords => Set<DictionaryWord>();
  public DbSet<DictionaryWordTag> DictionaryWordTags => Set<DictionaryWordTag>();
  public DbSet<Tag> Tags => Set<Tag>();

  /// <summary>TOEIC items of every part (questions, answers, passages, tag and knowledge links are owned by them).</summary>
  public DbSet<ToeicItem> ToeicItems => Set<ToeicItem>();
  // Children: only for the max+1 id generator (VogenIdValueGenerator); change them through ToeicItem.
  public DbSet<ToeicPassage> ToeicPassages => Set<ToeicPassage>();
  public DbSet<ToeicQuestion> ToeicQuestions => Set<ToeicQuestion>();
  public DbSet<ToeicAnswer> ToeicAnswers => Set<ToeicAnswer>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
  }

  public override int SaveChanges() =>
        SaveChangesAsync().GetAwaiter().GetResult();
}
