using System.Text.Json;
using Confluent.Kafka;
using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Models;
using RealtimeFeed.Application.Options;
using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Infrastructure.Configuration.Kafka;

public sealed class KafkaMarketTickPublisher : IMarketTickPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly FeedOptions _options;

    public KafkaMarketTickPublisher(FeedOptions options)
    {
        _options = options;

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = options.BootstrapServers,
            ClientId = "realtime-feed-producer",
            Acks = Acks.All,
            EnableIdempotence = true,
            LingerMs = 5,
            MessageTimeoutMs = 10000
        };

        _producer = new ProducerBuilder<string, string>(producerConfig).Build();
    }

    public async Task<PublishedMarketTick> PublishAsync(MarketTick tick, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(tick, KafkaJson.Options);

        try
        {
            var result = await _producer.ProduceAsync(
                _options.TopicName,
                new Message<string, string>
                {
                    Key = tick.Symbol,
                    Value = payload,
                    Headers = new Headers
                    {
                        { "event-type", "market-tick"u8.ToArray() },
                        { "content-type", "application/json"u8.ToArray() }
                    }
                },
                cancellationToken);

            return new PublishedMarketTick(result.TopicPartitionOffset.ToString());
        }
        catch (ProduceException<string, string> ex)
        {
            throw new InvalidOperationException($"Kafka produce failed: {ex.Error.Reason}", ex);
        }
    }

    public void Flush(TimeSpan timeout) => _producer.Flush(timeout);

    public void Dispose() => _producer.Dispose();
}
