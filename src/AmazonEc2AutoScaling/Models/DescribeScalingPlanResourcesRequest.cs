using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record DescribeScalingPlanResourcesRequest
{
    /// <summary>
    /// The name of the scaling plan.
    /// </summary>
    [JsonPropertyName("ScalingPlanName")]
    public required string ScalingPlanName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version number of the scaling plan. Currently, the only valid value is 1.
    /// </summary>
    [JsonPropertyName("ScalingPlanVersion")]
    public required int ScalingPlanVersion { get; init; }

    /// <summary>
    /// The maximum number of scalable resources to return. The value must be between 1 and 50. The default value is 50.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
