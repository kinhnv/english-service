using EnglishService.Infrastructure;

namespace EnglishService.Web.Configurations;

public static class ServiceConfigs
{
  public static IServiceCollection AddServiceConfigs(this IServiceCollection services, Microsoft.Extensions.Logging.ILogger logger, WebApplicationBuilder builder)
  {
    services.AddInfrastructureServices(builder.Configuration, logger)
            .AddMediatorSourceGen(logger);

    // Internal service behind the BFF: no CORS, no Firebase — the BFF sends the resolved user (InternalUserAuth.cs).
    services.AddAuthentication(InternalUserAuthHandler.Scheme)
      .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, InternalUserAuthHandler>(InternalUserAuthHandler.Scheme, null);
    services.AddAuthorization(o => o.AddPolicy("Authenticated", p => p.RequireAuthenticatedUser()));

    services.AddHealthChecks();
    return services;
  }
}
