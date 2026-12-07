using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record AutoScalingGroup
{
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
    /// The Amazon Resource Name (ARN) of the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingGroupARN")]
    public string? AutoScalingGroupArn { get; init; }

    /// <summary>
    /// The name of the associated launch configuration for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchConfigurationName")]
    public string? LaunchConfigurationName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplate")]
    public LaunchTemplateSpecification? LaunchTemplate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MixedInstancesPolicy")]
    public MixedInstancesPolicy? MixedInstancesPolicy { get; init; }

    /// <summary>
    /// The minimum size of the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("MinSize")]
    public required int MinSize { get; init; }

    /// <summary>
    /// The maximum size of the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("MaxSize")]
    public required int MaxSize { get; init; }

    /// <summary>
    /// The desired size of the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("DesiredCapacity")]
    public required int DesiredCapacity { get; init; }

    /// <summary>
    /// The predicted capacity of the group when it has a predictive scaling policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredictedCapacity")]
    public int? PredictedCapacity { get; init; }

    /// <summary>
    /// The duration of the default cooldown period, in seconds, for the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("DefaultCooldown")]
    public required int DefaultCooldown { get; init; }

    /// <summary>
    /// One or more Availability Zones for the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("AvailabilityZones")]
    public required IReadOnlyList<string> AvailabilityZones
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Availability Zone IDs where the Auto Scaling group can launch instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneIds")]
    public IReadOnlyList<string>? AvailabilityZoneIds { get; init; }

    /// <summary>
    /// One or more load balancers associated with the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerNames")]
    public IReadOnlyList<string>? LoadBalancerNames { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARN) of the target groups for your load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetGroupARNs")]
    public IReadOnlyList<string>? TargetGroupArNs { get; init; }

    /// <summary>
    /// One or more comma-separated health check types for the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("HealthCheckType")]
    public required string HealthCheckType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The duration of the health check grace period, in seconds, for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckGracePeriod")]
    public int? HealthCheckGracePeriod { get; init; }

    /// <summary>
    /// The EC2 instances associated with the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Instances")]
    public IReadOnlyList<Instance>? Instances { get; init; }

    /// <summary>
    /// The date and time the Auto Scaling group was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The suspended processes associated with the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspendedProcesses")]
    public IReadOnlyList<SuspendedProcess>? SuspendedProcesses { get; init; }

    /// <summary>
    /// The name of the placement group into which to launch EC2 instances for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementGroup")]
    public string? PlacementGroup { get; init; }

    /// <summary>
    /// One or more comma-separated subnet IDs for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPCZoneIdentifier")]
    public string? VpcZoneIdentifier { get; init; }

    /// <summary>
    /// The metrics enabled for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledMetrics")]
    public IReadOnlyList<EnabledMetric>? EnabledMetrics { get; init; }

    /// <summary>
    /// The current state of the Auto Scaling group when the DeleteAutoScalingGroup operation is in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The tags for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<TagDescription>? Tags { get; init; }

    /// <summary>
    /// The termination policies for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationPolicies")]
    public IReadOnlyList<string>? TerminationPolicies { get; init; }

    /// <summary>
    /// Indicates whether newly launched EC2 instances are protected from termination when scaling in for the Auto Scaling group. For more information about preventing instances from terminating on scale in, see Use instance scale-in protection in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewInstancesProtectedFromScaleIn")]
    public bool? NewInstancesProtectedFromScaleIn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service-linked role that the Auto Scaling group uses to call other Amazon Web Services on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceLinkedRoleARN")]
    public string? ServiceLinkedRoleArn { get; init; }

    /// <summary>
    /// The maximum amount of time, in seconds, that an EC2 instance can be in service for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxInstanceLifetime")]
    public int? MaxInstanceLifetime { get; init; }

    /// <summary>
    /// Indicates whether Capacity Rebalancing is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityRebalance")]
    public bool? CapacityRebalance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmPoolConfiguration")]
    public WarmPoolConfiguration? WarmPoolConfiguration { get; init; }

    /// <summary>
    /// The current size of the warm pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmPoolSize")]
    public int? WarmPoolSize { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public string? Context { get; init; }

    /// <summary>
    /// The unit of measurement for the value specified for desired capacity. Amazon EC2 Auto Scaling supports DesiredCapacityType for attribute-based instance type selection only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredCapacityType")]
    public string? DesiredCapacityType { get; init; }

    /// <summary>
    /// The duration of the default EC2 instance warmup time, in seconds, for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultInstanceWarmup")]
    public int? DefaultInstanceWarmup { get; init; }

    /// <summary>
    /// The traffic sources associated with this Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficSources")]
    public IReadOnlyList<TrafficSourceIdentifier>? TrafficSources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMaintenancePolicy")]
    public InstanceMaintenancePolicy? InstanceMaintenancePolicy { get; init; }

    /// <summary>
    /// The deletion protection setting for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public DeletionProtection? DeletionProtection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneDistribution")]
    public AvailabilityZoneDistribution? AvailabilityZoneDistribution { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneImpairmentPolicy")]
    public AvailabilityZoneImpairmentPolicy? AvailabilityZoneImpairmentPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationSpecification")]
    public CapacityReservationSpecification? CapacityReservationSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceLifecyclePolicy")]
    public InstanceLifecyclePolicy? InstanceLifecyclePolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public Operator? Operator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoScalingGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && AutoScalingGroupArn.ValueEquals(other.AutoScalingGroupArn)
            && LaunchConfigurationName.ValueEquals(other.LaunchConfigurationName)
            && LaunchTemplate.ValueEquals(other.LaunchTemplate)
            && MixedInstancesPolicy.ValueEquals(other.MixedInstancesPolicy)
            && MinSize.ValueEquals(other.MinSize)
            && MaxSize.ValueEquals(other.MaxSize)
            && DesiredCapacity.ValueEquals(other.DesiredCapacity)
            && PredictedCapacity.ValueEquals(other.PredictedCapacity)
            && DefaultCooldown.ValueEquals(other.DefaultCooldown)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && AvailabilityZoneIds.ValueEquals(other.AvailabilityZoneIds)
            && LoadBalancerNames.ValueEquals(other.LoadBalancerNames)
            && TargetGroupArNs.ValueEquals(other.TargetGroupArNs)
            && HealthCheckType.ValueEquals(other.HealthCheckType)
            && HealthCheckGracePeriod.ValueEquals(other.HealthCheckGracePeriod)
            && Instances.ValueEquals(other.Instances)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && SuspendedProcesses.ValueEquals(other.SuspendedProcesses)
            && PlacementGroup.ValueEquals(other.PlacementGroup)
            && VpcZoneIdentifier.ValueEquals(other.VpcZoneIdentifier)
            && EnabledMetrics.ValueEquals(other.EnabledMetrics)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && TerminationPolicies.ValueEquals(other.TerminationPolicies)
            && NewInstancesProtectedFromScaleIn.ValueEquals(other.NewInstancesProtectedFromScaleIn)
            && ServiceLinkedRoleArn.ValueEquals(other.ServiceLinkedRoleArn)
            && MaxInstanceLifetime.ValueEquals(other.MaxInstanceLifetime)
            && CapacityRebalance.ValueEquals(other.CapacityRebalance)
            && WarmPoolConfiguration.ValueEquals(other.WarmPoolConfiguration)
            && WarmPoolSize.ValueEquals(other.WarmPoolSize)
            && Context.ValueEquals(other.Context)
            && DesiredCapacityType.ValueEquals(other.DesiredCapacityType)
            && DefaultInstanceWarmup.ValueEquals(other.DefaultInstanceWarmup)
            && TrafficSources.ValueEquals(other.TrafficSources)
            && InstanceMaintenancePolicy.ValueEquals(other.InstanceMaintenancePolicy)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && AvailabilityZoneDistribution.ValueEquals(other.AvailabilityZoneDistribution)
            && AvailabilityZoneImpairmentPolicy.ValueEquals(other.AvailabilityZoneImpairmentPolicy)
            && CapacityReservationSpecification.ValueEquals(other.CapacityReservationSpecification)
            && InstanceLifecyclePolicy.ValueEquals(other.InstanceLifecyclePolicy)
            && Operator.ValueEquals(other.Operator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(AutoScalingGroupArn);
        hash.AddValue(LaunchConfigurationName);
        hash.AddValue(LaunchTemplate);
        hash.AddValue(MixedInstancesPolicy);
        hash.AddValue(MinSize);
        hash.AddValue(MaxSize);
        hash.AddValue(DesiredCapacity);
        hash.AddValue(PredictedCapacity);
        hash.AddValue(DefaultCooldown);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(AvailabilityZoneIds);
        hash.AddValue(LoadBalancerNames);
        hash.AddValue(TargetGroupArNs);
        hash.AddValue(HealthCheckType);
        hash.AddValue(HealthCheckGracePeriod);
        hash.AddValue(Instances);
        hash.AddValue(CreatedTime);
        hash.AddValue(SuspendedProcesses);
        hash.AddValue(PlacementGroup);
        hash.AddValue(VpcZoneIdentifier);
        hash.AddValue(EnabledMetrics);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(TerminationPolicies);
        hash.AddValue(NewInstancesProtectedFromScaleIn);
        hash.AddValue(ServiceLinkedRoleArn);
        hash.AddValue(MaxInstanceLifetime);
        hash.AddValue(CapacityRebalance);
        hash.AddValue(WarmPoolConfiguration);
        hash.AddValue(WarmPoolSize);
        hash.AddValue(Context);
        hash.AddValue(DesiredCapacityType);
        hash.AddValue(DefaultInstanceWarmup);
        hash.AddValue(TrafficSources);
        hash.AddValue(InstanceMaintenancePolicy);
        hash.AddValue(DeletionProtection);
        hash.AddValue(AvailabilityZoneDistribution);
        hash.AddValue(AvailabilityZoneImpairmentPolicy);
        hash.AddValue(CapacityReservationSpecification);
        hash.AddValue(InstanceLifecyclePolicy);
        hash.AddValue(Operator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
