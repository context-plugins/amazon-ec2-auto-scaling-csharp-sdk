using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LifecycleHookApi;

/// <summary>
/// The inputs of the DescribeLifecycleHooks operation.
/// </summary>
public sealed record DescribeLifecycleHooksRequest
{
    public required ActionDescribeLifecycleHooksRequest Body { get; init; }
}
