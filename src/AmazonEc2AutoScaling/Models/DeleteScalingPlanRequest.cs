using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record DeleteScalingPlanRequest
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
