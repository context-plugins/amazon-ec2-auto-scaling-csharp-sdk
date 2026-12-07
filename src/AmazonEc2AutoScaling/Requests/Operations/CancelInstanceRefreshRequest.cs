using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the CancelInstanceRefresh operation.
/// </summary>
public sealed record CancelInstanceRefreshRequest
{
    public required ActionCancelInstanceRefreshRequest Body { get; init; }
}
