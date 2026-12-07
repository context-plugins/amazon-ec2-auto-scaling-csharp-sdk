using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.AutoScalingGroupApi;

/// <summary>
/// The inputs of the DescribeAutoScalingGroups operation.
/// </summary>
public sealed record DescribeAutoScalingGroupsRequest
{
    public required ActionDescribeAutoScalingGroupsRequest Body { get; init; }
}
