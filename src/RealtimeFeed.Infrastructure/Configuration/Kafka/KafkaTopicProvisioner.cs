using Confluent.Kafka;
using Confluent.Kafka.Admin;
using RealtimeFeed.Application.Abstractions;
using RealtimeFeed.Application.Options;

namespace RealtimeFeed.Infrastructure.Configuration.Kafka;

public sealed class KafkaTopicProvisioner(FeedOptions options) : ITopicProvisioner
{
    public async Task EnsureTopicAsync(CancellationToken cancellationToken)
    {
        using var adminClient = new AdminClientBuilder(new AdminClientConfig
        {
            BootstrapServers = options.BootstrapServers
        }).Build();

        try
        {
            await adminClient.CreateTopicsAsync(
                new[]
                {
                    new TopicSpecification
                    {
                        Name = options.TopicName,
                        NumPartitions = 3,
                        ReplicationFactor = 1
                    }
                },
                new CreateTopicsOptions
                {
                    OperationTimeout = TimeSpan.FromSeconds(10),
                    RequestTimeout = TimeSpan.FromSeconds(15)
                });
        }
        catch (CreateTopicsException ex) when (ex.Results.Any(result => result.Error.Code == ErrorCode.TopicAlreadyExists))
        {
            return;
        }
        catch (CreateTopicsException ex)
        {
            var errors = string.Join(", ", ex.Results.Select(result => $"{result.Topic}: {result.Error.Reason}"));
            throw new InvalidOperationException($"Could not create Kafka topic. {errors}", ex);
        }

        cancellationToken.ThrowIfCancellationRequested();
    }
}
