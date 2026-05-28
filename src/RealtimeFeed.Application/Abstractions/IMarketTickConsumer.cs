using RealtimeFeed.Application.Models;

namespace RealtimeFeed.Application.Abstractions;

public interface IMarketTickConsumer
{
    IAsyncEnumerable<ConsumedMarketTick> ConsumeAsync(CancellationToken cancellationToken);
}
