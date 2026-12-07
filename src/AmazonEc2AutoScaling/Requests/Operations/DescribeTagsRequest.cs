using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeTags operation.
/// </summary>
public sealed record DescribeTagsRequest
{
    public required ActionDescribeTagsRequest Body { get; init; }
}
