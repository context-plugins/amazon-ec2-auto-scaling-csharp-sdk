using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the AttachInstances operation.
/// </summary>
public sealed record AttachInstancesRequest
{
    public required ActionAttachInstancesRequest Body { get; init; }
}
