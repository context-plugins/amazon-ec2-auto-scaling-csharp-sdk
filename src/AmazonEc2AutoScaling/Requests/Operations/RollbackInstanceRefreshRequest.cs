using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the RollbackInstanceRefresh operation.
/// </summary>
public sealed record RollbackInstanceRefreshRequest
{
    public required ActionRollbackInstanceRefreshRequest Body { get; init; }
}
