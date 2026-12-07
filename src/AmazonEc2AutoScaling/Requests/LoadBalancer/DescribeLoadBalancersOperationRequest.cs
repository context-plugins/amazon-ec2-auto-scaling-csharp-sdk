using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LoadBalancer;

/// <summary>
/// The inputs of the DescribeLoadBalancers operation.
/// </summary>
public sealed record DescribeLoadBalancersOperationRequest
{
    public required ActionDescribeLoadBalancersRequest Body { get; init; }
}
