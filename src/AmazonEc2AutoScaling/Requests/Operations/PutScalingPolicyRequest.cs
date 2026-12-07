using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the PutScalingPolicy operation.
/// </summary>
public sealed record PutScalingPolicyRequest
{
    public required ActionPutScalingPolicyRequest Body { get; init; }
}
