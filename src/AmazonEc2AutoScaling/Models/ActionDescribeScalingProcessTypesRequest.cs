using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionDescribeScalingProcessTypesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeScalingProcessTypes";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2011-01-01";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
