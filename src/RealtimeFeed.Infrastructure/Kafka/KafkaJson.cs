using System.Text.Json;

namespace RealtimeFeed.Infrastructure.Kafka;

internal static class KafkaJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };
}
