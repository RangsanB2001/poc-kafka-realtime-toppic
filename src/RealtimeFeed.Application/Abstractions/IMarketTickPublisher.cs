using RealtimeFeed.Application.Models;
using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Application.Abstractions;

public interface IMarketTickPublisher
{
    Task<PublishedMarketTick> PublishAsync(MarketTick tick, CancellationToken cancellationToken);

    void Flush(TimeSpan timeout);
}
