using RealtimeFeed.Application.Options;

namespace RealtimeFeed.Infrastructure.Configuration;

public static class EnvironmentFeedOptions
{
    public static FeedOptions Load()
    {
        return new FeedOptions
        {
            BootstrapServers = ReadSetting("KAFKA_BOOTSTRAP_SERVERS", FeedOptions.DefaultBootstrapServers),
            TopicName = ReadSetting("KAFKA_TOPIC", FeedOptions.DefaultTopicName),
            ConsumerGroupId = ReadSetting("CONSUMER_GROUP_ID", FeedOptions.DefaultConsumerGroupId),
            Symbols = ReadSetting("FEED_SYMBOLS", "AAPL,MSFT,PTT,KBANK,BTCUSDT")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            PublishInterval = TimeSpan.FromMilliseconds(ReadIntSetting("FEED_INTERVAL_MS", 500))
        };
    }

    private static string ReadSetting(string key, string fallback) =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key))
            ? fallback
            : Environment.GetEnvironmentVariable(key)!;

    private static int ReadIntSetting(string key, int fallback) =>
        int.TryParse(Environment.GetEnvironmentVariable(key), out var value) && value > 0
            ? value
            : fallback;
}
