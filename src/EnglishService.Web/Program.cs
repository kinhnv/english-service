using EnglishService.Web.Configurations;

var builder = WebApplication.CreateBuilder(args);

builder.AddLoggerConfigs();

using var loggerFactory = LoggerFactory.Create(config => config.AddConsole());
var startupLogger = loggerFactory.CreateLogger<Program>();
startupLogger.LogInformation("Starting web host");

builder.Services.AddServiceConfigs(startupLogger, builder);

builder.Services.AddFastEndpoints()
                .SwaggerDocument(o =>
                {
                  o.DocumentSettings = s =>
                  {
                    s.Title = "English Service API";
                    s.Version = "v1";
                  };
                  o.ShortSchemaNames = true;
                });

builder.Host.UseDefaultServiceProvider((ctx, options) =>
{
    options.ValidateScopes = ctx.HostingEnvironment.IsDevelopment();
    options.ValidateOnBuild = true;
});

var app = builder.Build();

await app.UseAppMiddlewareAndMigrate();

app.Run();

public partial class Program { }
