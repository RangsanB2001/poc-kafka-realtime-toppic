using Microsoft.Extensions.DependencyInjection;
using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Options;
using RealtimeFeed.Infrastructure.Configuration.Kafka;
using RealtimeFeed.Infrastructure.Outbox;

namespace RealtimeFeed.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddRealtimeFeedInfrastructure(this IServiceCollection services, FeedOptions options)
    {
        services.AddSingleton(options);
        services.AddSingleton<ITopicProvisioner, KafkaTopicProvisioner>();
        services.AddSingleton<IMarketTickPublisher, KafkaMarketTickPublisher>();
        services.AddSingleton<IMarketTickConsumer, KafkaMarketTickConsumer>();
        services.AddSingleton<SqliteOutboxStore>();
        services.AddSingleton<IMarketTickOutboxWriter>(sp => sp.GetRequiredService<SqliteOutboxStore>());
        services.AddSingleton<IOutboxMessageStore>(sp => sp.GetRequiredService<SqliteOutboxStore>());

        return services;
    }
}
