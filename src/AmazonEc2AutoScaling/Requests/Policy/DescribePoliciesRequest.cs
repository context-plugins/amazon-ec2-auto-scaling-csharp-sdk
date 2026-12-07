using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Policy;

/// <summary>
/// The inputs of the DescribePolicies operation.
/// </summary>
public sealed record DescribePoliciesRequest
{
    public required ActionDescribePoliciesRequest Body { get; init; }
}
