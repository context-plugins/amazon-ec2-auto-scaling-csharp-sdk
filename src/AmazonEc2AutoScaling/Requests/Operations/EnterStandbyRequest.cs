using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the EnterStandby operation.
/// </summary>
public sealed record EnterStandbyRequest
{
    public required ActionEnterStandbyRequest Body { get; init; }
}
