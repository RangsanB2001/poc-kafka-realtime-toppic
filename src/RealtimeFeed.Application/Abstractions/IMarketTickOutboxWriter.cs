using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Application.Abstractions;

public interface IMarketTickOutboxWriter
{
    Task SaveAsync(MarketTick tick, CancellationToken cancellationToken);
}
