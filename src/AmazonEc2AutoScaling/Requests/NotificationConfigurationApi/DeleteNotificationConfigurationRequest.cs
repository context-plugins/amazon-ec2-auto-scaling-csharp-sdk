using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.NotificationConfigurationApi;

/// <summary>
/// The inputs of the DeleteNotificationConfiguration operation.
/// </summary>
public sealed record DeleteNotificationConfigurationRequest
{
    public required ActionDeleteNotificationConfigurationRequest Body { get; init; }
}
