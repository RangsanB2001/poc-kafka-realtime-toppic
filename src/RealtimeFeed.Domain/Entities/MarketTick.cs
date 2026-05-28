namespace RealtimeFeed.Domain.Entities;

public sealed record MarketTick(
    string EventId,
    string Symbol,
    decimal Price,
    decimal ChangePercent,
    long Volume,
    DateTimeOffset OccurredAtUtc,
    string Source);
