using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LifecycleHookApi;

/// <summary>
/// The inputs of the PutLifecycleHook operation.
/// </summary>
public sealed record PutLifecycleHookRequest
{
    public required ActionPutLifecycleHookRequest Body { get; init; }
}
