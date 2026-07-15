using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Application.Models;

public sealed record PendingOutboxMessage(
    Guid Id,
    MarketTick Tick,
    int RetryCount);
