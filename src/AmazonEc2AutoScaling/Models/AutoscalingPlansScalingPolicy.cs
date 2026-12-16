using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record AutoscalingPlansScalingPolicy
{
    /// <summary>
    /// The name of the scaling policy.
    /// </summary>
    [JsonPropertyName("PolicyName")]
    public required string PolicyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of scaling policy.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("PolicyType")]
    public string PolicyType { get; private init; } = "TargetTrackingScaling";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetTrackingConfiguration")]
    public AutoscalingPlansTargetTrackingConfiguration? TargetTrackingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
