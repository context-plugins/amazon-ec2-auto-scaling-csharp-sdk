using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record ScalingInstruction
{
    /// <summary>
    /// The namespace of the AWS service.
    /// </summary>
    [JsonPropertyName("ServiceNamespace")]
    public required ServiceNamespace ServiceNamespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the resource. This string consists of the resource type and unique identifier. Auto Scaling group - The resource type is autoScalingGroup and the unique identifier is the name of the Auto Scaling group. Example: autoScalingGroup/my-asg. ECS service - The resource type is service and the unique identifier is the cluster name and service name. Example: service/default/sample-webapp. Spot Fleet request - The resource type is spot-fleet-request and the unique identifier is the Spot Fleet request ID. Example: spot-fleet-request/sfr-73fbd2ce-aa30-494c-8788-1cee4EXAMPLE. DynamoDB table - Th
    /// </summary>
    [JsonPropertyName("ResourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scalable dimension associated with the resource. autoscaling:autoScalingGroup:DesiredCapacity - The desired capacity of an Auto Scaling group. ecs:service:DesiredCount - The desired task count of an ECS service. ec2:spot-fleet-request:TargetCapacity - The target capacity of a Spot Fleet request. dynamodb:table:ReadCapacityUnits - The provisioned read capacity for a DynamoDB table. dynamodb:table:WriteCapacityUnits - The provisioned write capacity for a DynamoDB table. dynamodb:index:ReadCapacityUnits - The provisioned read capacity for a DynamoDB global secondary index. dynamodb:index:Writ
    /// </summary>
    [JsonPropertyName("ScalableDimension")]
    public required ScalableDimensionAutoScalingScalingPlanApi ScalableDimension
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum capacity of the resource.
    /// </summary>
    [JsonPropertyName("MinCapacity")]
    public required int MinCapacity { get; init; }

    /// <summary>
    /// The maximum capacity of the resource. The exception to this upper limit is if you specify a non-default setting for PredictiveScalingMaxCapacityBehavior.
    /// </summary>
    [JsonPropertyName("MaxCapacity")]
    public required int MaxCapacity { get; init; }

    /// <summary>
    /// The target tracking configurations (up to 10). Each of these structures must specify a unique scaling metric and a target value for the metric.
    /// </summary>
    [JsonPropertyName("TargetTrackingConfigurations")]
    public required IReadOnlyList<AutoscalingPlansTargetTrackingConfiguration> TargetTrackingConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredefinedLoadMetricSpecification")]
    public PredefinedLoadMetricSpecification? PredefinedLoadMetricSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomizedLoadMetricSpecification")]
    public CustomizedLoadMetricSpecification? CustomizedLoadMetricSpecification { get; init; }

    /// <summary>
    /// The amount of time, in seconds, to buffer the run time of scheduled scaling actions when scaling out. For example, if the forecast says to add capacity at 10:00 AM, and the buffer time is 5 minutes, then the run time of the corresponding scheduled scaling action will be 9:55 AM. The intention is to give resources time to be provisioned. For example, it can take a few minutes to launch an EC2 instance. The actual amount of time required depends on several factors, such as the size of the instance and whether there are startup scripts to complete. The value must be less than the forecast interva
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledActionBufferTime")]
    public int? ScheduledActionBufferTime { get; init; }

    /// <summary>
    /// Defines the behavior that should be applied if the forecast capacity approaches or exceeds the maximum capacity specified for the resource. The default value is SetForecastCapacityToMaxCapacity. The following are possible values: SetForecastCapacityToMaxCapacity - AWS Auto Scaling cannot scale resource capacity higher than the maximum capacity. The maximum capacity is enforced as a hard limit. SetMaxCapacityToForecastCapacity - AWS Auto Scaling may scale resource capacity higher than the maximum capacity to equal but not exceed forecast capacity. SetMaxCapacityAboveForecastCapacity - AWS Auto
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredictiveScalingMaxCapacityBehavior")]
    public PredictiveScalingMaxCapacityBehavior? PredictiveScalingMaxCapacityBehavior { get; init; }

    /// <summary>
    /// The size of the capacity buffer to use when the forecast capacity is close to or exceeds the maximum capacity. The value is specified as a percentage relative to the forecast capacity. For example, if the buffer is 10, this means a 10 percent buffer, such that if the forecast capacity is 50, and the maximum capacity is 40, then the effective maximum capacity is 55. Only valid when configuring predictive scaling. Required if the PredictiveScalingMaxCapacityBehavior is set to SetMaxCapacityAboveForecastCapacity, and cannot be used otherwise. The range is 1-100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredictiveScalingMaxCapacityBuffer")]
    public int? PredictiveScalingMaxCapacityBuffer { get; init; }

    /// <summary>
    /// The predictive scaling mode. The default value is ForecastAndScale. Otherwise, AWS Auto Scaling forecasts capacity but does not create any scheduled scaling actions based on the capacity forecast.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredictiveScalingMode")]
    public PredictiveScalingMode? PredictiveScalingMode { get; init; }

    /// <summary>
    /// Controls whether a resource's externally created scaling policies are kept or replaced. The default value is KeepExternalPolicies. If the parameter is set to ReplaceExternalPolicies, any scaling policies that are external to AWS Auto Scaling are deleted and new target tracking scaling policies created. Only valid when configuring dynamic scaling. Condition: The number of existing policies to be replaced must be less than or equal to 50. If there are more than 50 policies to be replaced, AWS Auto Scaling keeps all existing policies and does not create new ones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingPolicyUpdateBehavior")]
    public ScalingPolicyUpdateBehavior? ScalingPolicyUpdateBehavior { get; init; }

    /// <summary>
    /// Controls whether dynamic scaling by AWS Auto Scaling is disabled. When dynamic scaling is enabled, AWS Auto Scaling creates target tracking scaling policies based on the specified target tracking configurations. The default is enabled (false).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableDynamicScaling")]
    public bool? DisableDynamicScaling { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScalingInstruction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceNamespace.ValueEquals(other.ServiceNamespace)
            && ResourceId.ValueEquals(other.ResourceId)
            && ScalableDimension.ValueEquals(other.ScalableDimension)
            && MinCapacity.ValueEquals(other.MinCapacity)
            && MaxCapacity.ValueEquals(other.MaxCapacity)
            && TargetTrackingConfigurations.ValueEquals(other.TargetTrackingConfigurations)
            && PredefinedLoadMetricSpecification.ValueEquals(other.PredefinedLoadMetricSpecification)
            && CustomizedLoadMetricSpecification.ValueEquals(other.CustomizedLoadMetricSpecification)
            && ScheduledActionBufferTime.ValueEquals(other.ScheduledActionBufferTime)
            && PredictiveScalingMaxCapacityBehavior.ValueEquals(other.PredictiveScalingMaxCapacityBehavior)
            && PredictiveScalingMaxCapacityBuffer.ValueEquals(other.PredictiveScalingMaxCapacityBuffer)
            && PredictiveScalingMode.ValueEquals(other.PredictiveScalingMode)
            && ScalingPolicyUpdateBehavior.ValueEquals(other.ScalingPolicyUpdateBehavior)
            && DisableDynamicScaling.ValueEquals(other.DisableDynamicScaling)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceNamespace);
        hash.AddValue(ResourceId);
        hash.AddValue(ScalableDimension);
        hash.AddValue(MinCapacity);
        hash.AddValue(MaxCapacity);
        hash.AddValue(TargetTrackingConfigurations);
        hash.AddValue(PredefinedLoadMetricSpecification);
        hash.AddValue(CustomizedLoadMetricSpecification);
        hash.AddValue(ScheduledActionBufferTime);
        hash.AddValue(PredictiveScalingMaxCapacityBehavior);
        hash.AddValue(PredictiveScalingMaxCapacityBuffer);
        hash.AddValue(PredictiveScalingMode);
        hash.AddValue(ScalingPolicyUpdateBehavior);
        hash.AddValue(DisableDynamicScaling);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
