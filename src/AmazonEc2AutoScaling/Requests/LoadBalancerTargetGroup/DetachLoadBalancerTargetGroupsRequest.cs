using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LoadBalancerTargetGroup;

/// <summary>
/// The inputs of the DetachLoadBalancerTargetGroups operation.
/// </summary>
public sealed record DetachLoadBalancerTargetGroupsRequest
{
    public required ActionDetachLoadBalancerTargetGroupsRequest Body { get; init; }
}
