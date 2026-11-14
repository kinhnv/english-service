using Microsoft.EntityFrameworkCore.Diagnostics;
using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Core.MediaAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  // Replicas of MyAssistant tables (Kafka), id + needed columns only
  public DbSet<User> Users => Set<User>();
  public DbSet<KnowledgeTopic> KnowledgeTopics => Set<KnowledgeTopic>();

  /// <summary>TOEIC images (part 1) and audio (parts 1–4), served at /api/media/{id}.</summary>
  public DbSet<MediaFile> MediaFiles => Set<MediaFile>();

  public DbSet<DictionaryWord> DictionaryWords => Set<DictionaryWord>();
  public DbSet<UserDictionaryWordScore> UserDictionaryWordScores => Set<UserDictionaryWordScore>();
  public DbSet<UserToeicQuestionScore> UserToeicQuestionScores => Set<UserToeicQuestionScore>();
  public DbSet<UserToeicPart1QuestionScore> UserToeicPart1QuestionScores => Set<UserToeicPart1QuestionScore>();
  public DbSet<UserToeicPart2QuestionScore> UserToeicPart2QuestionScores => Set<UserToeicPart2QuestionScore>();
  public DbSet<DictionaryWordTag> DictionaryWordTags => Set<DictionaryWordTag>();
  public DbSet<Tag> Tags => Set<Tag>();
  public DbSet<ToeicQuestionPart5> ToeicQuestionPart5s => Set<ToeicQuestionPart5>();
  public DbSet<ToeicAnswer> ToeicAnswers => Set<ToeicAnswer>();
  public DbSet<ToeicQuestionPart5Tag> ToeicQuestionPart5Tags => Set<ToeicQuestionPart5Tag>();
  public DbSet<ToeicSession> ToeicSessions => Set<ToeicSession>();
  public DbSet<ToeicSessionAnswer> ToeicSessionAnswers => Set<ToeicSessionAnswer>();
  public DbSet<DictionaryQuizSession> DictionaryQuizSessions => Set<DictionaryQuizSession>();
  public DbSet<DictionaryQuizSessionAnswer> DictionaryQuizSessionAnswers => Set<DictionaryQuizSessionAnswer>();
  public DbSet<ToeicPassagePart6> ToeicPassagePart6s => Set<ToeicPassagePart6>();
  public DbSet<ToeicQuestionPart6> ToeicQuestionPart6s => Set<ToeicQuestionPart6>();
  public DbSet<ToeicPart6Answer> ToeicPart6Answers => Set<ToeicPart6Answer>();
  public DbSet<ToeicPart6Tag> ToeicPart6Tags => Set<ToeicPart6Tag>();
  public DbSet<ToeicPart6Knowledge> ToeicPart6Knowledges => Set<ToeicPart6Knowledge>();
  public DbSet<ToeicPassageSetPart7> ToeicPassageSetPart7s => Set<ToeicPassageSetPart7>();
  public DbSet<ToeicPassagePart7> ToeicPassagePart7s => Set<ToeicPassagePart7>();
  public DbSet<ToeicQuestionPart7> ToeicQuestionPart7s => Set<ToeicQuestionPart7>();
  public DbSet<ToeicPart7Answer> ToeicPart7Answers => Set<ToeicPart7Answer>();
  public DbSet<ToeicPart7Tag> ToeicPart7Tags => Set<ToeicPart7Tag>();
  public DbSet<ToeicPart7Knowledge> ToeicPart7Knowledges => Set<ToeicPart7Knowledge>();
  public DbSet<ToeicQuestionPart1> ToeicQuestionPart1s => Set<ToeicQuestionPart1>();
  public DbSet<ToeicPart1Knowledge> ToeicPart1Knowledges => Set<ToeicPart1Knowledge>();
  public DbSet<ToeicQuestionPart5Knowledge> ToeicQuestionPart5Knowledges => Set<ToeicQuestionPart5Knowledge>();
  public DbSet<ToeicPart1Answer> ToeicPart1Answers => Set<ToeicPart1Answer>();
  public DbSet<Part1ToeicSessionAnswer> Part1ToeicSessionAnswers => Set<Part1ToeicSessionAnswer>();
  public DbSet<ToeicQuestionPart2> ToeicQuestionPart2s => Set<ToeicQuestionPart2>();
  public DbSet<ToeicPart2Answer> ToeicPart2Answers => Set<ToeicPart2Answer>();
  public DbSet<ToeicPart2Knowledge> ToeicPart2Knowledges => Set<ToeicPart2Knowledge>();
  public DbSet<Part2QuizSessionAnswer> Part2QuizSessionAnswers => Set<Part2QuizSessionAnswer>();
  public DbSet<UserToeicPart6QuestionScore> UserToeicPart6QuestionScores => Set<UserToeicPart6QuestionScore>();
  public DbSet<Part6QuizSessionAnswer> Part6QuizSessionAnswers => Set<Part6QuizSessionAnswer>();
  public DbSet<UserToeicPart7QuestionScore> UserToeicPart7QuestionScores => Set<UserToeicPart7QuestionScore>();
  public DbSet<ToeicConversationPart3> ToeicConversationPart3s => Set<ToeicConversationPart3>();
  public DbSet<ToeicQuestionPart3> ToeicQuestionPart3s => Set<ToeicQuestionPart3>();
  public DbSet<ToeicPart3Answer> ToeicPart3Answers => Set<ToeicPart3Answer>();
  public DbSet<ToeicPart3Knowledge> ToeicPart3Knowledges => Set<ToeicPart3Knowledge>();
  public DbSet<ToeicPart3Tag> ToeicPart3Tags => Set<ToeicPart3Tag>();
  public DbSet<UserToeicPart3QuestionScore> UserToeicPart3QuestionScores => Set<UserToeicPart3QuestionScore>();
  public DbSet<Part3QuizSessionAnswer> Part3QuizSessionAnswers => Set<Part3QuizSessionAnswer>();
  public DbSet<Part7QuizSessionAnswer> Part7QuizSessionAnswers => Set<Part7QuizSessionAnswer>();
  public DbSet<ToeicTalkPart4> ToeicTalkPart4s => Set<ToeicTalkPart4>();
  public DbSet<ToeicQuestionPart4> ToeicQuestionPart4s => Set<ToeicQuestionPart4>();
  public DbSet<ToeicPart4Answer> ToeicPart4Answers => Set<ToeicPart4Answer>();
  public DbSet<ToeicPart4Knowledge> ToeicPart4Knowledges => Set<ToeicPart4Knowledge>();
  public DbSet<ToeicPart4Tag> ToeicPart4Tags => Set<ToeicPart4Tag>();
  public DbSet<UserToeicPart4QuestionScore> UserToeicPart4QuestionScores => Set<UserToeicPart4QuestionScore>();
  public DbSet<Part4QuizSessionAnswer> Part4QuizSessionAnswers => Set<Part4QuizSessionAnswer>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
  }

  public override int SaveChanges() =>
        SaveChangesAsync().GetAwaiter().GetResult();
}
