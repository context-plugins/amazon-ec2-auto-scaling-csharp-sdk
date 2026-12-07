using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LoadBalancerTargetGroup;

/// <summary>
/// The inputs of the DescribeLoadBalancerTargetGroups operation.
/// </summary>
public sealed record DescribeLoadBalancerTargetGroupsOperationRequest
{
    public required ActionDescribeLoadBalancerTargetGroupsRequest Body { get; init; }
}
