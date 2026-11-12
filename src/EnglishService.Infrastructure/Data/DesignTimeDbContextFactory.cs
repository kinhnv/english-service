using Microsoft.EntityFrameworkCore.Design;

namespace EnglishService.Infrastructure.Data;

/// <summary>For `dotnet ef migrations add` only (SQL Server provider, no real connection needed).</summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
  public AppDbContext CreateDbContext(string[] args) =>
    new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer("Server=.;Database=EnglishService;Trusted_Connection=True").Options);
}
