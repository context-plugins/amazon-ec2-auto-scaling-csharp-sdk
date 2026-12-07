using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LoadBalancer;

/// <summary>
/// The inputs of the AttachLoadBalancers operation.
/// </summary>
public sealed record AttachLoadBalancersRequest
{
    public required ActionAttachLoadBalancersRequest Body { get; init; }
}
