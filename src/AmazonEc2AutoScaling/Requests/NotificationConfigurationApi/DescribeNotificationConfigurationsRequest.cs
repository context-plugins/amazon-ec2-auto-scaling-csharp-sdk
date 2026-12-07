using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.NotificationConfigurationApi;

/// <summary>
/// The inputs of the DescribeNotificationConfigurations operation.
/// </summary>
public sealed record DescribeNotificationConfigurationsRequest
{
    public required ActionDescribeNotificationConfigurationsRequest Body { get; init; }
}
