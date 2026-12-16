using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record ActionUpdateAutoScalingGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "UpdateAutoScalingGroup";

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
    /// The name of the launch configuration. If you specify LaunchConfigurationName in your update request, you can't specify LaunchTemplate or MixedInstancesPolicy.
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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinSize")]
    public int? MinSize { get; init; }

    /// <summary>
    /// The maximum size of the Auto Scaling group. With a mixed instances policy that uses instance weighting, Amazon EC2 Auto Scaling may need to go above MaxSize to meet your capacity requirements. In this event, Amazon EC2 Auto Scaling will never go above MaxSize by more than your largest instance weight (weights that define how many units each instance contributes to the desired capacity of the group).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSize")]
    public int? MaxSize { get; init; }

    /// <summary>
    /// The desired capacity is the initial capacity of the Auto Scaling group after this operation completes and the capacity it attempts to maintain. This number must be greater than or equal to the minimum size of the group and less than or equal to the maximum size of the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredCapacity")]
    public int? DesiredCapacity { get; init; }

    /// <summary>
    /// Only needed if you use simple scaling policies. The amount of time, in seconds, between one scaling activity ending and another one starting due to simple scaling policies. For more information, see Scaling cooldowns for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultCooldown")]
    public int? DefaultCooldown { get; init; }

    /// <summary>
    /// One or more Availability Zones for the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// A list of Availability Zone IDs for the Auto Scaling group. You cannot specify both AvailabilityZones and AvailabilityZoneIds in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneIds")]
    public IReadOnlyList<string>? AvailabilityZoneIds { get; init; }

    /// <summary>
    /// A comma-separated value string of one or more health check types. The valid values are EC2, EBS, ELB, and VPC_LATTICE. EC2 is the default health check and cannot be disabled. For more information, see Health checks for instances in an Auto Scaling group in the Amazon EC2 Auto Scaling User Guide. Only specify EC2 if you must clear a value that was previously set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckType")]
    public string? HealthCheckType { get; init; }

    /// <summary>
    /// The amount of time, in seconds, that Amazon EC2 Auto Scaling waits before checking the health status of an EC2 instance that has come into service and marking it unhealthy due to a failed health check. This is useful if your instances do not immediately pass their health checks after they enter the InService state. For more information, see Set the health check grace period for an Auto Scaling group in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckGracePeriod")]
    public int? HealthCheckGracePeriod { get; init; }

    /// <summary>
    /// The name of an existing placement group into which to launch your instances. To remove the placement group setting, pass an empty string for placement-group. For more information about placement groups, see Placement groups in the Amazon EC2 User Guide. A cluster placement group is a logical grouping of instances within a single Availability Zone. You cannot specify multiple Availability Zones and a cluster placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementGroup")]
    public string? PlacementGroup { get; init; }

    /// <summary>
    /// A comma-separated list of subnet IDs for a virtual private cloud (VPC). If you specify VPCZoneIdentifier with AvailabilityZones, the subnets that you specify must reside in those Availability Zones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPCZoneIdentifier")]
    public string? VpcZoneIdentifier { get; init; }

    /// <summary>
    /// A policy or a list of policies that are used to select the instances to terminate. The policies are executed in the order that you list them. For more information, see Configure termination policies for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. Valid values: Default | AllocationStrategy | ClosestToNextInstanceHour | NewestInstance | OldestInstance | OldestLaunchConfiguration | OldestLaunchTemplate | arn:aws:lambda:region:account-id:function:my-function:my-alias
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationPolicies")]
    public IReadOnlyList<string>? TerminationPolicies { get; init; }

    /// <summary>
    /// Indicates whether newly launched instances are protected from termination by Amazon EC2 Auto Scaling when scaling in. For more information about preventing instances from terminating on scale in, see Use instance scale-in protection in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewInstancesProtectedFromScaleIn")]
    public bool? NewInstancesProtectedFromScaleIn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service-linked role that the Auto Scaling group uses to call other Amazon Web Services on your behalf. For more information, see Service-linked roles in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceLinkedRoleARN")]
    public string? ServiceLinkedRoleArn { get; init; }

    /// <summary>
    /// The maximum amount of time, in seconds, that an instance can be in service. The default is null. If specified, the value must be either 0 or a number equal to or greater than 86,400 seconds (1 day). To clear a previously set value, specify a new value of 0. For more information, see Replacing Auto Scaling instances based on maximum instance lifetime in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxInstanceLifetime")]
    public int? MaxInstanceLifetime { get; init; }

    /// <summary>
    /// Enables or disables Capacity Rebalancing. If Capacity Rebalancing is disabled, proactive replacement of at-risk Spot Instances does not occur. For more information, see Capacity Rebalancing in Auto Scaling to replace at-risk Spot Instances in the Amazon EC2 Auto Scaling User Guide. To suspend rebalancing across Availability Zones, use the SuspendProcesses API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityRebalance")]
    public bool? CapacityRebalance { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public string? Context { get; init; }

    /// <summary>
    /// The unit of measurement for the value specified for desired capacity. Amazon EC2 Auto Scaling supports DesiredCapacityType for attribute-based instance type selection only. For more information, see Create a mixed instances group using attribute-based instance type selection in the Amazon EC2 Auto Scaling User Guide. By default, Amazon EC2 Auto Scaling specifies units, which translates into number of instances. Valid values: units | vcpu | memory-mib
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredCapacityType")]
    public string? DesiredCapacityType { get; init; }

    /// <summary>
    /// The amount of time, in seconds, until a new instance is considered to have finished initializing and resource consumption to become stable after it enters the InService state. During an instance refresh, Amazon EC2 Auto Scaling waits for the warm-up period after it replaces an instance before it moves on to replacing the next instance. Amazon EC2 Auto Scaling also waits for the warm-up period before aggregating the metrics for new instances with existing instances in the Amazon CloudWatch metrics that are used for scaling, resulting in more reliable usage data. For more information, see Set th
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultInstanceWarmup")]
    public int? DefaultInstanceWarmup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMaintenancePolicy")]
    public InstanceMaintenancePolicy? InstanceMaintenancePolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneDistribution")]
    public AvailabilityZoneDistribution? AvailabilityZoneDistribution { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneImpairmentPolicy")]
    public AvailabilityZoneImpairmentPolicy? AvailabilityZoneImpairmentPolicy { get; init; }

    /// <summary>
    /// If you enable zonal shift with cross-zone disabled load balancers, capacity could become imbalanced across Availability Zones. To skip the validation, specify true. For more information, see Auto Scaling group zonal shift in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SkipZonalShiftValidation")]
    public bool? SkipZonalShiftValidation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationSpecification")]
    public CapacityReservationSpecification? CapacityReservationSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceLifecyclePolicy")]
    public InstanceLifecyclePolicy? InstanceLifecyclePolicy { get; init; }

    /// <summary>
    /// The deletion protection setting for the Auto Scaling group. This setting helps safeguard your Auto Scaling group and its instances by controlling whether the DeleteAutoScalingGroup operation is allowed. When deletion protection is enabled, users cannot delete the Auto Scaling group according to the specified protection level until the setting is changed back to a less restrictive level. The valid values are none, prevent-force-deletion, and prevent-all-deletion. Default: none For more information, see Configure deletion protection for your Amazon EC2 Auto Scaling resources in the Amazon EC2 Au
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public DeletionProtectionVariantEehtrr? DeletionProtection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionUpdateAutoScalingGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && LaunchConfigurationName.ValueEquals(other.LaunchConfigurationName)
            && LaunchTemplate.ValueEquals(other.LaunchTemplate)
            && MixedInstancesPolicy.ValueEquals(other.MixedInstancesPolicy)
            && MinSize.ValueEquals(other.MinSize)
            && MaxSize.ValueEquals(other.MaxSize)
            && DesiredCapacity.ValueEquals(other.DesiredCapacity)
            && DefaultCooldown.ValueEquals(other.DefaultCooldown)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && AvailabilityZoneIds.ValueEquals(other.AvailabilityZoneIds)
            && HealthCheckType.ValueEquals(other.HealthCheckType)
            && HealthCheckGracePeriod.ValueEquals(other.HealthCheckGracePeriod)
            && PlacementGroup.ValueEquals(other.PlacementGroup)
            && VpcZoneIdentifier.ValueEquals(other.VpcZoneIdentifier)
            && TerminationPolicies.ValueEquals(other.TerminationPolicies)
            && NewInstancesProtectedFromScaleIn.ValueEquals(other.NewInstancesProtectedFromScaleIn)
            && ServiceLinkedRoleArn.ValueEquals(other.ServiceLinkedRoleArn)
            && MaxInstanceLifetime.ValueEquals(other.MaxInstanceLifetime)
            && CapacityRebalance.ValueEquals(other.CapacityRebalance)
            && Context.ValueEquals(other.Context)
            && DesiredCapacityType.ValueEquals(other.DesiredCapacityType)
            && DefaultInstanceWarmup.ValueEquals(other.DefaultInstanceWarmup)
            && InstanceMaintenancePolicy.ValueEquals(other.InstanceMaintenancePolicy)
            && AvailabilityZoneDistribution.ValueEquals(other.AvailabilityZoneDistribution)
            && AvailabilityZoneImpairmentPolicy.ValueEquals(other.AvailabilityZoneImpairmentPolicy)
            && SkipZonalShiftValidation.ValueEquals(other.SkipZonalShiftValidation)
            && CapacityReservationSpecification.ValueEquals(other.CapacityReservationSpecification)
            && InstanceLifecyclePolicy.ValueEquals(other.InstanceLifecyclePolicy)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(LaunchConfigurationName);
        hash.AddValue(LaunchTemplate);
        hash.AddValue(MixedInstancesPolicy);
        hash.AddValue(MinSize);
        hash.AddValue(MaxSize);
        hash.AddValue(DesiredCapacity);
        hash.AddValue(DefaultCooldown);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(AvailabilityZoneIds);
        hash.AddValue(HealthCheckType);
        hash.AddValue(HealthCheckGracePeriod);
        hash.AddValue(PlacementGroup);
        hash.AddValue(VpcZoneIdentifier);
        hash.AddValue(TerminationPolicies);
        hash.AddValue(NewInstancesProtectedFromScaleIn);
        hash.AddValue(ServiceLinkedRoleArn);
        hash.AddValue(MaxInstanceLifetime);
        hash.AddValue(CapacityRebalance);
        hash.AddValue(Context);
        hash.AddValue(DesiredCapacityType);
        hash.AddValue(DefaultInstanceWarmup);
        hash.AddValue(InstanceMaintenancePolicy);
        hash.AddValue(AvailabilityZoneDistribution);
        hash.AddValue(AvailabilityZoneImpairmentPolicy);
        hash.AddValue(SkipZonalShiftValidation);
        hash.AddValue(CapacityReservationSpecification);
        hash.AddValue(InstanceLifecyclePolicy);
        hash.AddValue(DeletionProtection);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
