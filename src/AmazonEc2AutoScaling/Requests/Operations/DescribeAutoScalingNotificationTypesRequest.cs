using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAutoScalingNotificationTypes operation.
/// </summary>
public sealed record DescribeAutoScalingNotificationTypesRequest
{
    public required ActionDescribeAutoScalingNotificationTypesRequest Body { get; init; }
}
