using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the SetInstanceHealth operation.
/// </summary>
public sealed record SetInstanceHealthRequest
{
    public required ActionSetInstanceHealthRequest Body { get; init; }
}
