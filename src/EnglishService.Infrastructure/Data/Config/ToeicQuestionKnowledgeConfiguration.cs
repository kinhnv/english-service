using EnglishService.Core.ToeicAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicQuestionKnowledgeConfiguration : IEntityTypeConfiguration<ToeicQuestionKnowledge>
{
  public void Configure(EntityTypeBuilder<ToeicQuestionKnowledge> builder)
  {
    builder.HasKey(e => new { e.QuestionId, e.KnowledgeId });
    builder.Property(e => e.QuestionId).HasVogenConversion().IsRequired();
    builder.HasOne<ToeicQuestion>().WithMany().HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.Cascade);
  }
}
