using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.Infrastructure.Data.Config;

public class ToeicSessionConfiguration : IEntityTypeConfiguration<ToeicSession>
{
  public void Configure(EntityTypeBuilder<ToeicSession> builder)
  {
    builder.Property(e => e.Id)
      .HasValueGenerator<VogenIdValueGenerator<AppDbContext, ToeicSession, ToeicSessionId>>()
      .HasVogenConversion()
      .IsRequired();

    builder.Property(e => e.StartedAt).IsRequired();

    builder.Property(e => e.TotalQuestions).IsRequired();

    builder.Property(e => e.CorrectCount).IsRequired();

    builder.Property(e => e.UserId).HasVogenConversion().IsRequired();

    builder.HasOne<User>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);

    builder.Property(e => e.Part)
      .HasConversion(x => x.Value, x => ToeicPart.FromValue(x))
      .IsRequired()
      .HasDefaultValueSql("5");

    builder.HasIndex(s => s.UserId);
  }
}
