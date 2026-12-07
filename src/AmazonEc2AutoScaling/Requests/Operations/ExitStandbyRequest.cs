using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the ExitStandby operation.
/// </summary>
public sealed record ExitStandbyRequest
{
    public required ActionExitStandbyRequest Body { get; init; }
}
