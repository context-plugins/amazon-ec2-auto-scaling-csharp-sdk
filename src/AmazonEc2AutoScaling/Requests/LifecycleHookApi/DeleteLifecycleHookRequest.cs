using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LifecycleHookApi;

/// <summary>
/// The inputs of the DeleteLifecycleHook operation.
/// </summary>
public sealed record DeleteLifecycleHookRequest
{
    public required ActionDeleteLifecycleHookRequest Body { get; init; }
}
