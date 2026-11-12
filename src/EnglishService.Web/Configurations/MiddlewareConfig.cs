using EnglishService.Infrastructure.Data;
using Scalar.AspNetCore;

namespace EnglishService.Web.Configurations;

public static class MiddlewareConfig
{
  public const string PathBase = "/english-service";

  public static async Task<IApplicationBuilder> UseAppMiddlewareAndMigrate(this WebApplication app)
  {
    app.UsePathBase(PathBase);

    if (app.Environment.IsDevelopment())
      app.UseDeveloperExceptionPage();
    else
    {
      app.UseDefaultExceptionHandler(); // from FastEndpoints
      app.UseHsts();
    }

    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapHealthChecks("/health").AllowAnonymous();

    app.UseAppFastEndpoints();

    // MyAssistant's MCP reads /openapi/v1.json to expose these endpoints as tools.
    app.UseSwaggerGen(options => options.Path = "/openapi/{documentName}.json",
      settings =>
      {
        settings.Path = "/swagger";
        settings.DocumentPath = "/openapi/{documentName}.json";
      });
    app.MapScalarApiReference(options =>
    {
      options.WithTitle("English Service API");
      options.WithOpenApiRoutePattern("/openapi/{documentName}.json");
    });

    if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
    {
      using var scope = app.Services.CreateScope();
      await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    return app;
  }

  /// <summary>Endpoint discovery + default "Authenticated" policy.</summary>
  public static WebApplication UseAppFastEndpoints(this WebApplication app)
  {
    app.UseFastEndpoints(c =>
    {
      c.Endpoints.Configurator = ep =>
      {
        if (ep.AnonymousVerbs?.Any() != true)
          ep.Policies("Authenticated");
      };
    });
    return app;
  }
}
