using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.WarmPool;

/// <summary>
/// The inputs of the DeleteWarmPool operation.
/// </summary>
public sealed record DeleteWarmPoolRequest
{
    public required ActionDeleteWarmPoolRequest Body { get; init; }
}
