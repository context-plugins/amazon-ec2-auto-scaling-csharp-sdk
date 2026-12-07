using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeTerminationPolicyTypes operation.
/// </summary>
public sealed record DescribeTerminationPolicyTypesRequest
{
    public required ActionDescribeTerminationPolicyTypesRequest Body { get; init; }
}
