using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ScalingPolicy
{
    /// <summary>
    /// The name of the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingGroupName")]
    public string? AutoScalingGroupName { get; init; }

    /// <summary>
    /// The name of the scaling policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyName")]
    public string? PolicyName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyARN")]
    public string? PolicyArn { get; init; }

    /// <summary>
    /// One of the following policy types: TargetTrackingScaling StepScaling SimpleScaling (default) PredictiveScaling For more information, see Target tracking scaling policies and Step and simple scaling policies in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyType")]
    public string? PolicyType { get; init; }

    /// <summary>
    /// Specifies how the scaling adjustment is interpreted (for example, an absolute number or a percentage). The valid values are ChangeInCapacity, ExactCapacity, and PercentChangeInCapacity.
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
    /// The minimum value to scale by when the adjustment type is PercentChangeInCapacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinAdjustmentMagnitude")]
    public int? MinAdjustmentMagnitude { get; init; }

    /// <summary>
    /// The amount by which to scale, based on the specified adjustment type. A positive value adds to the current capacity while a negative number removes from the current capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingAdjustment")]
    public int? ScalingAdjustment { get; init; }

    /// <summary>
    /// The duration of the policy's cooldown period, in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cooldown")]
    public int? Cooldown { get; init; }

    /// <summary>
    /// A set of adjustments that enable you to scale based on the size of the alarm breach.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepAdjustments")]
    public IReadOnlyList<StepAdjustment>? StepAdjustments { get; init; }

    /// <summary>
    /// The aggregation type for the CloudWatch metrics. The valid values are Minimum, Maximum, and Average.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricAggregationType")]
    public string? MetricAggregationType { get; init; }

    /// <summary>
    /// The estimated time, in seconds, until a newly launched instance can contribute to the CloudWatch metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedInstanceWarmup")]
    public int? EstimatedInstanceWarmup { get; init; }

    /// <summary>
    /// The CloudWatch alarms related to the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Alarms")]
    public IReadOnlyList<Alarm>? Alarms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetTrackingConfiguration")]
    public TargetTrackingConfiguration? TargetTrackingConfiguration { get; init; }

    /// <summary>
    /// Indicates whether the policy is enabled (true) or disabled (false).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredictiveScalingConfiguration")]
    public PredictiveScalingConfiguration? PredictiveScalingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScalingPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && PolicyName.ValueEquals(other.PolicyName)
            && PolicyArn.ValueEquals(other.PolicyArn)
            && PolicyType.ValueEquals(other.PolicyType)
            && AdjustmentType.ValueEquals(other.AdjustmentType)
            && MinAdjustmentStep.ValueEquals(other.MinAdjustmentStep)
            && MinAdjustmentMagnitude.ValueEquals(other.MinAdjustmentMagnitude)
            && ScalingAdjustment.ValueEquals(other.ScalingAdjustment)
            && Cooldown.ValueEquals(other.Cooldown)
            && StepAdjustments.ValueEquals(other.StepAdjustments)
            && MetricAggregationType.ValueEquals(other.MetricAggregationType)
            && EstimatedInstanceWarmup.ValueEquals(other.EstimatedInstanceWarmup)
            && Alarms.ValueEquals(other.Alarms)
            && TargetTrackingConfiguration.ValueEquals(other.TargetTrackingConfiguration)
            && Enabled.ValueEquals(other.Enabled)
            && PredictiveScalingConfiguration.ValueEquals(other.PredictiveScalingConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(PolicyName);
        hash.AddValue(PolicyArn);
        hash.AddValue(PolicyType);
        hash.AddValue(AdjustmentType);
        hash.AddValue(MinAdjustmentStep);
        hash.AddValue(MinAdjustmentMagnitude);
        hash.AddValue(ScalingAdjustment);
        hash.AddValue(Cooldown);
        hash.AddValue(StepAdjustments);
        hash.AddValue(MetricAggregationType);
        hash.AddValue(EstimatedInstanceWarmup);
        hash.AddValue(Alarms);
        hash.AddValue(TargetTrackingConfiguration);
        hash.AddValue(Enabled);
        hash.AddValue(PredictiveScalingConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
