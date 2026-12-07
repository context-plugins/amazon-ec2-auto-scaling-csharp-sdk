using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAccountSettings operation.
/// </summary>
public sealed record DescribeAccountSettingsRequest
{
    public required ActionDescribeAccountSettingsRequest Body { get; init; }
}
