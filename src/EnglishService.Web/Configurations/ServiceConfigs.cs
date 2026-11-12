using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using EnglishService.Infrastructure;

namespace EnglishService.Web.Configurations;

public static class ServiceConfigs
{
  public static IServiceCollection AddServiceConfigs(this IServiceCollection services, Microsoft.Extensions.Logging.ILogger logger, WebApplicationBuilder builder)
  {
    services.AddInfrastructureServices(builder.Configuration, logger)
            .AddMediatorSourceGen(logger);

    var origins = builder.Configuration.GetSection("CorsOrigins").Get<string[]>() ?? [];
    var isDev = builder.Environment.IsDevelopment();
    services.AddCors(options =>
      options.AddDefaultPolicy(policy =>
      {
        policy.AllowAnyHeader().AllowAnyMethod();
        if (isDev)
          policy.SetIsOriginAllowed(origin => new Uri(origin).Host is "localhost" or "127.0.0.1");
        else if (origins.Length > 0)
          policy.WithOrigins(origins);
        else
          policy.AllowAnyOrigin();
      }));

    var projectId = builder.Configuration["Firebase:ProjectId"]
      ?? throw new InvalidOperationException("Firebase:ProjectId not configured.");

    // Same Firebase project as MyAssistant: the web app and MyAssistant's MCP send the user's ID token.
    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
      .AddJwtBearer(options =>
      {
        options.Authority = $"https://securetoken.google.com/{projectId}";
        options.TokenValidationParameters = new TokenValidationParameters
        {
          ValidateIssuer = true,
          ValidIssuer = $"https://securetoken.google.com/{projectId}",
          ValidateAudience = true,
          ValidAudience = projectId,
          ValidateLifetime = true,
        };
      });

    services.AddAuthorization(o =>
    {
      o.AddPolicy("Authenticated", p => p
        .RequireAuthenticatedUser()
        .RequireAssertion(ctx => AllowedUsers.IsAllowed(ctx.User)));
    });

    services.AddHealthChecks();
    return services;
  }
}
