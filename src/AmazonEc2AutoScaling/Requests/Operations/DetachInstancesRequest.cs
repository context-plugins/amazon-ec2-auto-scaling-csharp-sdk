using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DetachInstances operation.
/// </summary>
public sealed record DetachInstancesRequest
{
    public required ActionDetachInstancesRequest Body { get; init; }
}
