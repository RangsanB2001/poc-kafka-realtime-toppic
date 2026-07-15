using System.Text.Json;

namespace RealtimeFeed.Infrastructure.Configuration.Kafka;

internal static class KafkaJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };
}
