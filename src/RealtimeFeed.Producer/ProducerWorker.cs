using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RealtimeFeed.Application.Options;
using RealtimeFeed.Application.UseCases;

namespace RealtimeFeed.Producer;

public sealed class ProducerWorker(
    EnqueueRealtimeFeedUseCase enqueueUseCase,
    DispatchOutboxMessagesUseCase dispatchUseCase,
    FeedOptions options,
    ILogger<ProducerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "Starting realtime feed producer with outbox. Topic={Topic}, BootstrapServers={BootstrapServers}, EnqueueInterval={EnqueueIntervalMilliseconds}ms, DispatchInterval={DispatchIntervalMilliseconds}ms, OutboxDb={OutboxDatabasePath}",
            options.TopicName,
            options.BootstrapServers,
            options.PublishInterval.TotalMilliseconds,
            options.OutboxDispatchInterval.TotalMilliseconds,
            options.OutboxDatabasePath);

        var enqueueTask = enqueueUseCase.ExecuteAsync(
            options.PublishInterval,
            tick =>
            {
                logger.LogInformation(
                    "Enqueued {Symbol} {Price:N2} ({ChangePercent:N3}%) to local outbox",
                    tick.Symbol,
                    tick.Price,
                    tick.ChangePercent);

                return Task.CompletedTask;
            },
            ex =>
            {
                logger.LogError(ex, "Producer failed to enqueue a market tick.");
                return Task.CompletedTask;
            },
            stoppingToken);

        var dispatchTask = dispatchUseCase.ExecuteAsync(
            options.OutboxDispatchInterval,
            options.OutboxBatchSize,
            (tick, published) =>
            {
                logger.LogInformation(
                    "Dispatched {Symbol} {Price:N2} ({ChangePercent:N3}%) from outbox to {TopicPartitionOffset}",
                    tick.Symbol,
                    tick.Price,
                    tick.ChangePercent,
                    published.TopicPartitionOffset);

                return Task.CompletedTask;
            },
            (message, ex) =>
            {
                logger.LogWarning(
                    ex,
                    "Outbox dispatch failed. OutboxMessageId={OutboxMessageId}, Symbol={Symbol}, RetryCount={RetryCount}",
                    message.Id,
                    message.Tick.Symbol,
                    message.RetryCount + 1);

                return Task.CompletedTask;
            },
            ex =>
            {
                logger.LogError(ex, "Outbox dispatcher failed while ensuring Kafka topic.");
                return Task.CompletedTask;
            },
            stoppingToken);

        await Task.WhenAll(enqueueTask, dispatchTask);

        logger.LogInformation("Realtime feed producer stopped.");
    }
}
