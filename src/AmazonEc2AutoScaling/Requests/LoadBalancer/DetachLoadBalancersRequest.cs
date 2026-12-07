using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LoadBalancer;

/// <summary>
/// The inputs of the DetachLoadBalancers operation.
/// </summary>
public sealed record DetachLoadBalancersRequest
{
    public required ActionDetachLoadBalancersRequest Body { get; init; }
}
