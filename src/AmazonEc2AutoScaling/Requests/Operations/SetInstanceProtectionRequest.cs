using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the SetInstanceProtection operation.
/// </summary>
public sealed record SetInstanceProtectionRequest
{
    public required ActionSetInstanceProtectionRequest Body { get; init; }
}
