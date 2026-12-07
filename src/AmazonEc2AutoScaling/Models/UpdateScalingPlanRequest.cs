using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record UpdateScalingPlanRequest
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
    /// The version number of the scaling plan. The only valid value is 1. Currently, you cannot have multiple scaling plan versions.
    /// </summary>
    [JsonPropertyName("ScalingPlanVersion")]
    public required int ScalingPlanVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSource")]
    public ApplicationSource? ApplicationSource { get; init; }

    /// <summary>
    /// The scaling instructions. For more information, see ScalingInstruction in the AWS Auto Scaling API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingInstructions")]
    public IReadOnlyList<ScalingInstruction>? ScalingInstructions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateScalingPlanRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScalingPlanName.ValueEquals(other.ScalingPlanName)
            && ScalingPlanVersion.ValueEquals(other.ScalingPlanVersion)
            && ApplicationSource.ValueEquals(other.ApplicationSource)
            && ScalingInstructions.ValueEquals(other.ScalingInstructions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScalingPlanName);
        hash.AddValue(ScalingPlanVersion);
        hash.AddValue(ApplicationSource);
        hash.AddValue(ScalingInstructions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
