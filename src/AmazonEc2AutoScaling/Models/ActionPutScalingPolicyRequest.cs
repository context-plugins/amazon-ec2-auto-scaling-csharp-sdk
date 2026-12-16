using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionPutScalingPolicyRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "PutScalingPolicy";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2011-01-01";

    /// <summary>
    /// The name of the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("AutoScalingGroupName")]
    public required string AutoScalingGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the policy.
    /// </summary>
    [JsonPropertyName("PolicyName")]
    public required string PolicyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One of the following policy types: TargetTrackingScaling StepScaling SimpleScaling (default) PredictiveScaling
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyType")]
    public string? PolicyType { get; init; }

    /// <summary>
    /// Specifies how the scaling adjustment is interpreted (for example, an absolute number or a percentage). The valid values are ChangeInCapacity, ExactCapacity, and PercentChangeInCapacity. Required if the policy type is StepScaling or SimpleScaling. For more information, see Scaling adjustment types in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdjustmentType")]
    public string? AdjustmentType { get; init; }

    /// <summary>
    /// Available for backward compatibility. Use MinAdjustmentMagnitude instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinAdjustmentStep")]
    public int? MinAdjustmentStep { get; init; }

    /// <summary>
    /// The minimum value to scale by when the adjustment type is PercentChangeInCapacity. For example, suppose that you create a step scaling policy to scale out an Auto Scaling group by 25 percent and you specify a MinAdjustmentMagnitude of 2. If the group has 4 instances and the scaling policy is performed, 25 percent of 4 is 1. However, because you specified a MinAdjustmentMagnitude of 2, Amazon EC2 Auto Scaling scales out the group by 2 instances. Valid only if the policy type is StepScaling or SimpleScaling. For more information, see Scaling adjustment types in the Amazon EC2 Auto Scaling User G
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinAdjustmentMagnitude")]
    public int? MinAdjustmentMagnitude { get; init; }

    /// <summary>
    /// The amount by which to scale, based on the specified adjustment type. A positive value adds to the current capacity while a negative number removes from the current capacity. For exact capacity, you must specify a non-negative value. Required if the policy type is SimpleScaling. (Not used with any other policy type.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingAdjustment")]
    public int? ScalingAdjustment { get; init; }

    /// <summary>
    /// A cooldown period, in seconds, that applies to a specific simple scaling policy. When a cooldown period is specified here, it overrides the default cooldown. Valid only if the policy type is SimpleScaling. For more information, see Scaling cooldowns for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. Default: None
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cooldown")]
    public int? Cooldown { get; init; }

    /// <summary>
    /// The aggregation type for the CloudWatch metrics. The valid values are Minimum, Maximum, and Average. If the aggregation type is null, the value is treated as Average. Valid only if the policy type is StepScaling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricAggregationType")]
    public string? MetricAggregationType { get; init; }

    /// <summary>
    /// A set of adjustments that enable you to scale based on the size of the alarm breach. Required if the policy type is StepScaling. (Not used with any other policy type.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepAdjustments")]
    public IReadOnlyList<StepAdjustment>? StepAdjustments { get; init; }

    /// <summary>
    /// Not needed if the default instance warmup is defined for the group. The estimated time, in seconds, until a newly launched instance can contribute to the CloudWatch metrics. This warm-up period applies to instances launched due to a specific target tracking or step scaling policy. When a warm-up period is specified here, it overrides the default instance warmup. Valid only if the policy type is TargetTrackingScaling or StepScaling. The default is to use the value for the default instance warmup defined for the group. If default instance warmup is null, then EstimatedInstanceWarmup falls back t
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedInstanceWarmup")]
    public int? EstimatedInstanceWarmup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetTrackingConfiguration")]
    public TargetTrackingConfiguration? TargetTrackingConfiguration { get; init; }

    /// <summary>
    /// Indicates whether the scaling policy is enabled or disabled. The default is enabled. For more information, see Disable a scaling policy for an Auto Scaling group in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredictiveScalingConfiguration")]
    public PredictiveScalingConfiguration? PredictiveScalingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionPutScalingPolicyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && PolicyName.ValueEquals(other.PolicyName)
            && PolicyType.ValueEquals(other.PolicyType)
            && AdjustmentType.ValueEquals(other.AdjustmentType)
            && MinAdjustmentStep.ValueEquals(other.MinAdjustmentStep)
            && MinAdjustmentMagnitude.ValueEquals(other.MinAdjustmentMagnitude)
            && ScalingAdjustment.ValueEquals(other.ScalingAdjustment)
            && Cooldown.ValueEquals(other.Cooldown)
            && MetricAggregationType.ValueEquals(other.MetricAggregationType)
            && StepAdjustments.ValueEquals(other.StepAdjustments)
            && EstimatedInstanceWarmup.ValueEquals(other.EstimatedInstanceWarmup)
            && TargetTrackingConfiguration.ValueEquals(other.TargetTrackingConfiguration)
            && Enabled.ValueEquals(other.Enabled)
            && PredictiveScalingConfiguration.ValueEquals(other.PredictiveScalingConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(PolicyName);
        hash.AddValue(PolicyType);
        hash.AddValue(AdjustmentType);
        hash.AddValue(MinAdjustmentStep);
        hash.AddValue(MinAdjustmentMagnitude);
        hash.AddValue(ScalingAdjustment);
        hash.AddValue(Cooldown);
        hash.AddValue(MetricAggregationType);
        hash.AddValue(StepAdjustments);
        hash.AddValue(EstimatedInstanceWarmup);
        hash.AddValue(TargetTrackingConfiguration);
        hash.AddValue(Enabled);
        hash.AddValue(PredictiveScalingConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
