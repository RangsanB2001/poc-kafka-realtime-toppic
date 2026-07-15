using System.Runtime.CompilerServices;
using System.Text.Json;
using Confluent.Kafka;
using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Models;
using RealtimeFeed.Application.Options;
using RealtimeFeed.Domain.Entities;

namespace RealtimeFeed.Infrastructure.Configuration.Kafka;

public sealed class KafkaMarketTickConsumer(FeedOptions options) : IMarketTickConsumer
{
    public async IAsyncEnumerable<ConsumedMarketTick> ConsumeAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = options.BootstrapServers,
            GroupId = options.ConsumerGroupId,
            ClientId = "realtime-feed-consumer",
            AutoOffsetReset = AutoOffsetReset.Latest,
            EnableAutoCommit = false,
            EnablePartitionEof = false
        };

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe(options.TopicName);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                ConsumeResult<string, string> result;

                try
                {
                    result = consumer.Consume(cancellationToken);
                }
                catch (ConsumeException ex)
                {
                    throw new InvalidOperationException($"Kafka consume failed: {ex.Error.Reason}", ex);
                }

                MarketTick? tick;

                try
                {
                    tick = JsonSerializer.Deserialize<MarketTick>(result.Message.Value, KafkaJson.Options);
                }
                catch (JsonException ex)
                {
                    throw new InvalidOperationException("Could not parse feed message.", ex);
                }

                if (tick is null)
                {
                    continue;
                }

                yield return new ConsumedMarketTick(
                    tick,
                    result.Partition.Value,
                    result.Offset.Value);

                consumer.Commit(result);

                await Task.Yield();
            }
        }
        finally
        {
            consumer.Close();
        }
    }
}
