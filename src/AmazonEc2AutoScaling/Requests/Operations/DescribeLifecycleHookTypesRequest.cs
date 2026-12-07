using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeLifecycleHookTypes operation.
/// </summary>
public sealed record DescribeLifecycleHookTypesRequest
{
    public required ActionDescribeLifecycleHookTypesRequest Body { get; init; }
}
