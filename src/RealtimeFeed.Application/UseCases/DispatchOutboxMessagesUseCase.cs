using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Models;
using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Application.UseCases;

public sealed class DispatchOutboxMessagesUseCase(
    ITopicProvisioner topicProvisioner,
    IOutboxMessageStore outboxStore,
    IMarketTickPublisher publisher)
{
    public async Task ExecuteAsync(
        TimeSpan dispatchInterval,
        int batchSize,
        Func<MarketTick, PublishedMarketTick, Task> onPublished,
        Func<PendingOutboxMessage, Exception, Task> onFailed,
        Func<Exception, Task> onError,
        CancellationToken cancellationToken)
    {
        try
        {
            await EnsureTopicWithRetryAsync(onError, cancellationToken);

            while (!cancellationToken.IsCancellationRequested)
            {
                var pendingMessages = await outboxStore.GetPendingAsync(batchSize, cancellationToken);

                if (pendingMessages.Count == 0)
                {
                    await Task.Delay(dispatchInterval, cancellationToken);
                    continue;
                }

                foreach (var message in pendingMessages)
                {
                    try
                    {
                        var published = await publisher.PublishAsync(message.Tick, cancellationToken);
                        await outboxStore.MarkAsPublishedAsync(message.Id, DateTimeOffset.UtcNow, cancellationToken);
                        await onPublished(message.Tick, published);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        await outboxStore.MarkAsFailedAsync(message.Id, ex.Message, cancellationToken);
                        await onFailed(message, ex);
                    }
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Host shutdown exits the dispatch loop cleanly.
        }
        finally
        {
            publisher.Flush(TimeSpan.FromSeconds(10));
        }
    }

    private async Task EnsureTopicWithRetryAsync(
        Func<Exception, Task> onError,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await topicProvisioner.EnsureTopicAsync(cancellationToken);
                return;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                await onError(ex);
                await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            }
        }
    }
}
