using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Models;
using RealtimeFeed.Application.Services;
using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Application.UseCases;

public sealed class PublishRealtimeFeedUseCase(
    ITopicProvisioner topicProvisioner,
    IMarketTickPublisher publisher,
    MarketTickFeedSimulator feedSimulator)
{
    public async Task ExecuteAsync(
        TimeSpan publishInterval,
        Func<MarketTick, PublishedMarketTick, Task> onPublished,
        Func<Exception, Task> onError,
        CancellationToken cancellationToken)
    {
        try
        {
            await EnsureTopicWithRetryAsync(onError, cancellationToken);

            while (!cancellationToken.IsCancellationRequested)
            {
                var tick = feedSimulator.Next();

                try
                {
                    var published = await publisher.PublishAsync(tick, cancellationToken);
                    await onPublished(tick, published);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    await onError(ex);
                }

                await Task.Delay(publishInterval, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Ctrl+C exits the publish loop cleanly.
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
