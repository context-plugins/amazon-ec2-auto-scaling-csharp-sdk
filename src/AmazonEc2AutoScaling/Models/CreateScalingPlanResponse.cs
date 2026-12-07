using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record CreateScalingPlanResponse
{
    /// <summary>
    /// The version number of the scaling plan. This value is always 1. Currently, you cannot have multiple scaling plan versions.
    /// </summary>
    [JsonPropertyName("ScalingPlanVersion")]
    public required int ScalingPlanVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
