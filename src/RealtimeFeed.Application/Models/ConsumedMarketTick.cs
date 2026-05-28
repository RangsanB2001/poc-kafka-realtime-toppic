using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Application.Models;

public sealed record ConsumedMarketTick(
    MarketTick Tick,
    int Partition,
    long Offset);
