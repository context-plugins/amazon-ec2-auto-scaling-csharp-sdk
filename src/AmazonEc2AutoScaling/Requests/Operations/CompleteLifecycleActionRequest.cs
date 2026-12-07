using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the CompleteLifecycleAction operation.
/// </summary>
public sealed record CompleteLifecycleActionRequest
{
    public required ActionCompleteLifecycleActionRequest Body { get; init; }
}
