using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Services;
using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Application.UseCases;

public sealed class EnqueueRealtimeFeedUseCase(
    IMarketTickOutboxWriter outboxWriter,
    MarketTickFeedSimulator feedSimulator)
{
    public async Task ExecuteAsync(
        TimeSpan enqueueInterval,
        Func<MarketTick, Task> onEnqueued,
        Func<Exception, Task> onError,
        CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var tick = feedSimulator.Next();

                try
                {
                    await outboxWriter.SaveAsync(tick, cancellationToken);
                    await onEnqueued(tick);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    await onError(ex);
                }

                await Task.Delay(enqueueInterval, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Host shutdown exits the enqueue loop cleanly.
        }
    }
}
