using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record CreateScalingPlanRequest
{
    /// <summary>
    /// The name of the scaling plan. Names cannot contain vertical bars, colons, or forward slashes.
    /// </summary>
    [JsonPropertyName("ScalingPlanName")]
    public required string ScalingPlanName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ApplicationSource")]
    public required ApplicationSource ApplicationSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scaling instructions. For more information, see ScalingInstruction in the AWS Auto Scaling API Reference.
    /// </summary>
    [JsonPropertyName("ScalingInstructions")]
    public required IReadOnlyList<ScalingInstruction> ScalingInstructions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateScalingPlanRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScalingPlanName.ValueEquals(other.ScalingPlanName)
            && ApplicationSource.ValueEquals(other.ApplicationSource)
            && ScalingInstructions.ValueEquals(other.ScalingInstructions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScalingPlanName);
        hash.AddValue(ApplicationSource);
        hash.AddValue(ScalingInstructions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
