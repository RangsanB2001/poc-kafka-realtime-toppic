using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Models;

namespace RealtimeFeed.Application.UseCases;

public sealed class ConsumeRealtimeFeedUseCase(
    ITopicProvisioner topicProvisioner,
    IMarketTickConsumer consumer)
{
    public async Task ExecuteAsync(
        Func<ConsumedMarketTick, Task> onMessage,
        Func<Exception, Task> onError,
        CancellationToken cancellationToken)
    {
        await EnsureTopicWithRetryAsync(onError, cancellationToken);

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await foreach (var message in consumer.ConsumeAsync(cancellationToken))
                {
                    await onMessage(message);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                await onError(ex);
                await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            }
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
