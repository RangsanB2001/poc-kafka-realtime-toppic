using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RealtimeFeed.Application.Options;
using RealtimeFeed.Application.UseCases;

namespace RealtimeFeed.Consumer;

public sealed class ConsumerWorker(
    ConsumeRealtimeFeedUseCase useCase,
    FeedOptions options,
    ILogger<ConsumerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "Starting realtime feed consumer. Topic={Topic}, BootstrapServers={BootstrapServers}, ConsumerGroup={ConsumerGroup}",
            options.TopicName,
            options.BootstrapServers,
            options.ConsumerGroupId);

        await useCase.ExecuteAsync(
            message =>
            {
                var tick = message.Tick;

                logger.LogInformation(
                    "Consumed {Symbol} {Price:N2} ({ChangePercent:N3}%) Volume={Volume} Partition={Partition} Offset={Offset} OccurredAtUtc={OccurredAtUtc:O}",
                    tick.Symbol,
                    tick.Price,
                    tick.ChangePercent,
                    tick.Volume,
                    message.Partition,
                    message.Offset,
                    tick.OccurredAtUtc);

                return Task.CompletedTask;
            },
            ex =>
            {
                logger.LogWarning(ex, "Consumer worker is waiting for the realtime feed to become available.");
                return Task.CompletedTask;
            },
            stoppingToken);

        logger.LogInformation("Realtime feed consumer stopped.");
    }
}
