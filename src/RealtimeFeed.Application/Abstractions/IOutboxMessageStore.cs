using RealtimeFeed.Application.Models;

namespace RealtimeFeed.Application.Abstractions;

public interface IOutboxMessageStore
{
    Task<IReadOnlyCollection<PendingOutboxMessage>> GetPendingAsync(
        int batchSize,
        CancellationToken cancellationToken);

    Task MarkAsPublishedAsync(
        Guid outboxMessageId,
        DateTimeOffset publishedAtUtc,
        CancellationToken cancellationToken);

    Task MarkAsFailedAsync(
        Guid outboxMessageId,
        string error,
        CancellationToken cancellationToken);
}
