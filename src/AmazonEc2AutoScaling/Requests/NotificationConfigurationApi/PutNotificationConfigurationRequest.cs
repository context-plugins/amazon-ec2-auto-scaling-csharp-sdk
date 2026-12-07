using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.NotificationConfigurationApi;

/// <summary>
/// The inputs of the PutNotificationConfiguration operation.
/// </summary>
public sealed record PutNotificationConfigurationRequest
{
    public required ActionPutNotificationConfigurationRequest Body { get; init; }
}
