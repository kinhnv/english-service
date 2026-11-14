using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Data.Queries;
using EnglishService.Infrastructure.Kafka;
using EnglishService.Infrastructure.Services;
using EnglishService.Infrastructure.Toeic;
using EnglishService.UseCases;
using EnglishService.UseCases.Dictionary;
using EnglishService.UseCases.Toeic;
using EnglishService.Core.UserAggregate;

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
           .AddScoped<EnglishService.UseCases.Toeic.Knowledge.IListToeicQuestionsByKnowledgeTopicQueryService, ListToeicQuestionsByKnowledgeTopicQueryService>()
           .AddScoped<IListDictionaryWordsQueryService, ListDictionaryWordsQueryService>()
           .AddScoped<IGetDictionaryWordByIdQueryService, GetDictionaryWordByIdQueryService>()
           .AddScoped<IListTagsQueryService, ListTagsQueryService>()
           .AddScoped<EnglishService.UseCases.Knowledge.IListKnowledgeTopicsQueryService, ListKnowledgeTopicsQueryService>()
           .AddScoped<IListToeicQuestionPart5sQueryService, ListToeicQuestionPart5sQueryService>()
           .AddScoped<IListToeicQuestionPart1QueryService, ListToeicQuestionPart1QueryService>()
           .AddScoped<IListToeicQuestionPart2QueryService, ListToeicQuestionPart2QueryService>()
           .AddScoped<IListToeicSessionsQueryService, ListToeicSessionsQueryService>()
           .AddScoped<IListToeicTalkPart4sQueryService, ListToeicTalkPart4sQueryService>()
           .AddScoped<IListToeicConversationPart3sQueryService, ListToeicConversationPart3sQueryService>()
           .AddScoped<IListToeicPassagePart6sQueryService, ListToeicPassagePart6sQueryService>()
           .AddScoped<IListToeicPassageSetPart7sQueryService, ListToeicPassageSetPart7sQueryService>()
           .AddScoped<IListDictionaryQuizSessionsQueryService, ListDictionaryQuizSessionsQueryService>()
           .AddScoped<IGetDictionaryQuizSessionDetailQueryService, GetDictionaryQuizSessionDetailQueryService>()
           .AddScoped<IGetDictionaryQuizCandidateWordsQueryService, GetDictionaryQuizCandidateWordsQueryService>()
           .AddScoped<IGetRandomToeicQuestionPart5sService, GetRandomToeicQuestionPart5sService>()
           .AddScoped<IGetRandomToeicQuestionPart1sService, GetRandomToeicQuestionPart1sService>()
           .AddScoped<IGetRandomToeicQuestionPart2sService, GetRandomToeicQuestionPart2sService>()
           .AddScoped<IGetRandomToeicPassagePart6sService, GetRandomToeicPassagePart6sService>()
           .AddScoped<IGetRandomToeicPassageSetPart7sService, GetRandomToeicPassageSetPart7sService>()
           .AddScoped<IGetRandomToeicTalkPart4sService, GetRandomToeicTalkPart4sService>()
           .AddScoped<IGetRandomToeicConversationPart3sService, GetRandomToeicConversationPart3sService>()
           ;

    services.AddHttpContextAccessor();
    services.AddScoped<ICurrentUserService, CurrentUserService>();
    services.AddScoped<EnglishService.UseCases.Common.IToeicHistory, ToeicHistory>();

    services.Configure<KafkaOptions>(config.GetSection(KafkaOptions.SectionName));
    services.AddSingleton<IDictionaryQuizSessionPublisher, KafkaDictionaryQuizSessionPublisher>();
    if (config.GetValue<bool>($"{KafkaOptions.SectionName}:Enabled"))
    {
      services.AddHostedService<KafkaTopicInitializer>();
      services.AddHostedService<ReplicaConsumer>();
    }

    logger.LogInformation("{Project} services registered", "Infrastructure");
    return services;
  }
}
