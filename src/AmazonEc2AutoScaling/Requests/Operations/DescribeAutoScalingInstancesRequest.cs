using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAutoScalingInstances operation.
/// </summary>
public sealed record DescribeAutoScalingInstancesRequest
{
    public required ActionDescribeAutoScalingInstancesRequest Body { get; init; }
}
