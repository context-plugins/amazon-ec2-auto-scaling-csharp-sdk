using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Policy;

/// <summary>
/// The inputs of the ExecutePolicy operation.
/// </summary>
public sealed record ExecutePolicyRequest
{
    public required ActionExecutePolicyRequest Body { get; init; }
}
