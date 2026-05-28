using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Application.Services;

public sealed class MarketTickFeedSimulator
{
    private readonly Dictionary<string, decimal> _prices;

    public MarketTickFeedSimulator(IEnumerable<string> symbols)
    {
        _prices = symbols
            .Where(symbol => !string.IsNullOrWhiteSpace(symbol))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                symbol => symbol.Trim().ToUpperInvariant(),
                _ => Math.Round((decimal)(Random.Shared.NextDouble() * 900 + 20), 2));

        if (_prices.Count == 0)
        {
            throw new ArgumentException("At least one feed symbol is required.", nameof(symbols));
        }
    }

    public MarketTick Next()
    {
        var symbol = _prices.Keys.ElementAt(Random.Shared.Next(_prices.Count));
        var previousPrice = _prices[symbol];
        var changeRatio = (decimal)(Random.Shared.NextDouble() * 0.02 - 0.01);
        var price = Math.Max(0.01m, Math.Round(previousPrice * (1 + changeRatio), 2));

        _prices[symbol] = price;

        return new MarketTick(
            EventId: Guid.NewGuid().ToString("N"),
            Symbol: symbol,
            Price: price,
            ChangePercent: Math.Round(changeRatio * 100, 3),
            Volume: Random.Shared.NextInt64(100, 50000),
            OccurredAtUtc: DateTimeOffset.UtcNow,
            Source: "feed-simulator");
    }
}
