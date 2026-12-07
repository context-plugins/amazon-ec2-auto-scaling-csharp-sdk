using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LoadBalancerTargetGroup;

/// <summary>
/// The inputs of the AttachLoadBalancerTargetGroups operation.
/// </summary>
public sealed record AttachLoadBalancerTargetGroupsRequest
{
    public required ActionAttachLoadBalancerTargetGroupsRequest Body { get; init; }
}
