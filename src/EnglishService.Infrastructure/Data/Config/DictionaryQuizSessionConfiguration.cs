using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class DictionaryQuizSessionConfiguration : IEntityTypeConfiguration<DictionaryQuizSession>
{
    public void Configure(EntityTypeBuilder<DictionaryQuizSession> builder)
    {
        builder.Property(e => e.Id)
            .HasValueGenerator<VogenIdValueGenerator<AppDbContext, DictionaryQuizSession, DictionaryQuizSessionId>>()
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.StartedAt).IsRequired();

        builder.Property(e => e.TotalQuestions).IsRequired();

        builder.Property(e => e.CorrectCount).IsRequired();

        builder.Property(e => e.UserId).HasVogenConversion().IsRequired();

        builder.HasOne<User>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.UserId);

        builder.HasMany(e => e.Answers)
            .WithOne()
            .HasForeignKey(a => a.DictionaryQuizSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.StartedAt).IsDescending();
    }
}
