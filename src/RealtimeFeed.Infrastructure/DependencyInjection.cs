using Microsoft.Extensions.DependencyInjection;
using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Options;
using RealtimeFeed.Infrastructure.Kafka;

namespace RealtimeFeed.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddRealtimeFeedInfrastructure(
        this IServiceCollection services,
        FeedOptions options)
    {
        services.AddSingleton(options);
        services.AddSingleton<ITopicProvisioner, KafkaTopicProvisioner>();
        services.AddSingleton<IMarketTickPublisher, KafkaMarketTickPublisher>();
        services.AddSingleton<IMarketTickConsumer, KafkaMarketTickConsumer>();

        return services;
    }
}
