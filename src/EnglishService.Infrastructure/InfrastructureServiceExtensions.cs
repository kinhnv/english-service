using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Data.Queries;
using EnglishService.Infrastructure.Kafka;
using EnglishService.Infrastructure.Services;
using EnglishService.UseCases;
using EnglishService.UseCases.Dictionary;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure;

public static class InfrastructureServiceExtensions
{
  public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, ConfigurationManager config, ILogger logger)
  {
    string connectionString = config.GetConnectionString("DefaultConnection")
      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    services.AddScoped<EventDispatchInterceptor>();
    services.AddScoped<IDomainEventDispatcher, MediatorDomainEventDispatcher>();

    bool useSqlite = connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase);
    services.AddDbContext<AppDbContext>((provider, options) =>
    {
      if (useSqlite) options.UseSqlite(connectionString);
      else options.UseSqlServer(connectionString);
      options.AddInterceptors(provider.GetRequiredService<EventDispatchInterceptor>());
    });
    services.AddScoped<DbContext>(sp => sp.GetRequiredService<AppDbContext>());

    services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>))
           .AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>))
           .AddScoped<IListDictionaryWordsQueryService, ListDictionaryWordsQueryService>()
           .AddScoped<IGetDictionaryWordByIdQueryService, GetDictionaryWordByIdQueryService>()
           .AddScoped<IListTagsQueryService, ListTagsQueryService>()
           .AddScoped<EnglishService.UseCases.Learning.ILearningService, LearningService>()
           .AddScoped<EnglishService.UseCases.Toeic.IToeicItemQueries, ToeicItemQueries>()
           .AddScoped<EnglishService.UseCases.Toeic.IToeicImportKeys, ToeicImportKeys>()
           .AddScoped<EnglishService.UseCases.Toeic.IToeicKnowledgeLinks, ToeicKnowledgeLinks>()
           .AddScoped<EnglishService.UseCases.Knowledge.IListKnowledgeTopicsQueryService, ListKnowledgeTopicsQueryService>()
           ;


    services.Configure<KafkaOptions>(config.GetSection(KafkaOptions.SectionName));
    if (config.GetValue<bool>($"{KafkaOptions.SectionName}:Enabled"))
    {
      services.AddHostedService<ReplicaConsumer>();
    }

    logger.LogInformation("{Project} services registered", "Infrastructure");
    return services;
  }
}
