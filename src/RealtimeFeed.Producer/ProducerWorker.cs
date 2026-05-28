using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RealtimeFeed.Application.Options;
using RealtimeFeed.Application.UseCases;

namespace RealtimeFeed.Producer;

public sealed class ProducerWorker(
    PublishRealtimeFeedUseCase useCase,
    FeedOptions options,
    ILogger<ProducerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "Starting realtime feed producer. Topic={Topic}, BootstrapServers={BootstrapServers}, Interval={IntervalMilliseconds}ms",
            options.TopicName,
            options.BootstrapServers,
            options.PublishInterval.TotalMilliseconds);

        await useCase.ExecuteAsync(
            options.PublishInterval,
            (tick, published) =>
            {
                logger.LogInformation(
                    "Published {Symbol} {Price:N2} ({ChangePercent:N3}%) to {TopicPartitionOffset}",
                    tick.Symbol,
                    tick.Price,
                    tick.ChangePercent,
                    published.TopicPartitionOffset);

                return Task.CompletedTask;
            },
            ex =>
            {
                logger.LogError(ex, "Producer failed to publish a market tick.");
                return Task.CompletedTask;
            },
            stoppingToken);

        logger.LogInformation("Realtime feed producer stopped.");
    }
}
