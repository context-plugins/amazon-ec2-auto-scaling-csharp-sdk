using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.WarmPool;

/// <summary>
/// The inputs of the PutWarmPool operation.
/// </summary>
public sealed record PutWarmPoolRequest
{
    public required ActionPutWarmPoolRequest Body { get; init; }
}
