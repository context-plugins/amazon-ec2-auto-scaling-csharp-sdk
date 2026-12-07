using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the StartInstanceRefresh operation.
/// </summary>
public sealed record StartInstanceRefreshRequest
{
    public required ActionStartInstanceRefreshRequest Body { get; init; }
}
