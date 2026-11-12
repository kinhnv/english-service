using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class DictionaryQuizSessionAnswerConfiguration : IEntityTypeConfiguration<DictionaryQuizSessionAnswer>
{
    public void Configure(EntityTypeBuilder<DictionaryQuizSessionAnswer> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.DictionaryQuizSessionId)
            .HasVogenConversion()
            .IsRequired();

        builder.Property(e => e.DictionaryWordId)
            .HasVogenConversion()
            .IsRequired();
        builder.HasOne<DictionaryWord>()
            .WithMany()
            .HasForeignKey(a => a.DictionaryWordId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsCorrect).IsRequired();

        builder.Property(e => e.Mode)
            .HasConversion(x => x.Value, x => DictionaryQuizMode.FromValue(x))
            .IsRequired();
    }
}
