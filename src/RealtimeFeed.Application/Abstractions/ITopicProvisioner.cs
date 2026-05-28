namespace RealtimeFeed.Application.Abstractions;

public interface ITopicProvisioner
{
    Task EnsureTopicAsync(CancellationToken cancellationToken);
}
