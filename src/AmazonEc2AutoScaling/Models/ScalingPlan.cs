using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record ScalingPlan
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
    /// The version number of the scaling plan.
    /// </summary>
    [JsonPropertyName("ScalingPlanVersion")]
    public required int ScalingPlanVersion { get; init; }

    [JsonPropertyName("ApplicationSource")]
    public required ApplicationSource ApplicationSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scaling instructions.
    /// </summary>
    [JsonPropertyName("ScalingInstructions")]
    public required IReadOnlyList<ScalingInstruction> ScalingInstructions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the scaling plan. Active - The scaling plan is active. ActiveWithProblems - The scaling plan is active, but the scaling configuration for one or more resources could not be applied. CreationInProgress - The scaling plan is being created. CreationFailed - The scaling plan could not be created. DeletionInProgress - The scaling plan is being deleted. DeletionFailed - The scaling plan could not be deleted. UpdateInProgress - The scaling plan is being updated. UpdateFailed - The scaling plan could not be updated.
    /// </summary>
    [JsonPropertyName("StatusCode")]
    public required StatusCodeAutoScalingScalingPlanApi StatusCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A simple message about the current status of the scaling plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The Unix time stamp when the scaling plan entered the current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusStartTime")]
    public DateTimeOffset? StatusStartTime { get; init; }

    /// <summary>
    /// The Unix time stamp when the scaling plan was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScalingPlan? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScalingPlanName.ValueEquals(other.ScalingPlanName)
            && ScalingPlanVersion.ValueEquals(other.ScalingPlanVersion)
            && ApplicationSource.ValueEquals(other.ApplicationSource)
            && ScalingInstructions.ValueEquals(other.ScalingInstructions)
            && StatusCode.ValueEquals(other.StatusCode)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && StatusStartTime.ValueEquals(other.StatusStartTime)
            && CreationTime.ValueEquals(other.CreationTime)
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
        hash.AddValue(StatusCode);
        hash.AddValue(StatusMessage);
        hash.AddValue(StatusStartTime);
        hash.AddValue(CreationTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
