namespace RealtimeFeed.Application.Options;

public sealed record FeedOptions
{
    public const string DefaultBootstrapServers = "localhost:9094";
    public const string DefaultTopicName = "realtime.feed.market-ticks";
    public const string DefaultConsumerGroupId = "realtime-feed-console";
    public const string DefaultOutboxDatabasePath = "outbox/realtime-feed-outbox.db";

    public string BootstrapServers { get; init; } = DefaultBootstrapServers;
    public string TopicName { get; init; } = DefaultTopicName;
    public string ConsumerGroupId { get; init; } = DefaultConsumerGroupId;
    public IReadOnlyCollection<string> Symbols { get; init; } = new[] { "AAPL", "MSFT", "PTT", "KBANK", "BTCUSDT" };
    public TimeSpan PublishInterval { get; init; } = TimeSpan.FromMilliseconds(500);
    public TimeSpan OutboxDispatchInterval { get; init; } = TimeSpan.FromMilliseconds(500);
    public int OutboxBatchSize { get; init; } = 20;
    public string OutboxDatabasePath { get; init; } = DefaultOutboxDatabasePath;
}
