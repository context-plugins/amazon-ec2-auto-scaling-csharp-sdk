using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record InstancesDistribution
{
    /// <summary>
    /// The allocation strategy to apply to your On-Demand Instances when they are launched. Possible instance types are determined by the launch template overrides that you specify. The following lists the valid values: lowest-price Uses price to determine which instance types are the highest priority, launching the lowest priced instance types within an Availability Zone first. This is the default value for Auto Scaling groups that specify InstanceRequirements. prioritized You set the order of instance types for the launch template overrides from highest to lowest priority (from first to last in the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandAllocationStrategy")]
    public string? OnDemandAllocationStrategy { get; init; }

    /// <summary>
    /// The minimum amount of the Auto Scaling group's capacity that must be fulfilled by On-Demand Instances. This base portion is launched first as your group scales. This number has the same unit of measurement as the group's desired capacity. If you change the default unit of measurement (number of instances) by specifying weighted capacity values in your launch template overrides list, or by changing the default desired capacity type setting of the group, you must specify this number using the same unit of measurement. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandBaseCapacity")]
    public int? OnDemandBaseCapacity { get; init; }

    /// <summary>
    /// Controls the percentages of On-Demand Instances and Spot Instances for your additional capacity beyond OnDemandBaseCapacity. Expressed as a number (for example, 20 specifies 20% On-Demand Instances, 80% Spot Instances). If set to 100, only On-Demand Instances are used. Default: 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandPercentageAboveBaseCapacity")]
    public int? OnDemandPercentageAboveBaseCapacity { get; init; }

    /// <summary>
    /// The allocation strategy to apply to your Spot Instances when they are launched. Possible instance types are determined by the launch template overrides that you specify. The following lists the valid values: capacity-optimized Requests Spot Instances using pools that are optimally chosen based on the available Spot capacity. This strategy has the lowest risk of interruption. To give certain instance types a higher chance of launching first, use capacity-optimized-prioritized. capacity-optimized-prioritized You set the order of instance types for the launch template overrides from highest to lo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotAllocationStrategy")]
    public string? SpotAllocationStrategy { get; init; }

    /// <summary>
    /// The number of Spot Instance pools across which to allocate your Spot Instances. The Spot pools are determined from the different instance types in the overrides. Valid only when the SpotAllocationStrategy is lowest-price. Value must be in the range of 1–20. Default: 2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotInstancePools")]
    public int? SpotInstancePools { get; init; }

    /// <summary>
    /// The maximum price per unit hour that you are willing to pay for a Spot Instance. If your maximum price is lower than the Spot price for the instance types that you selected, your Spot Instances are not launched. We do not recommend specifying a maximum price because it can lead to increased interruptions. When Spot Instances launch, you pay the current Spot price. To remove a maximum price that you previously set, include the property but specify an empty string ("") for the value. If you specify a maximum price, your instances will be interrupted more frequently than if you do not specify one
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotMaxPrice")]
    public string? SpotMaxPrice { get; init; }

    /// <summary>
    /// The Distribution Segments configuration. Each segment contains an ordered list of capacity types to prioritize. For more information, see Use Distribution Segments to target multiple capacity types in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DistributionSegments")]
    public IReadOnlyList<DistributionSegment>? DistributionSegments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstancesDistribution? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OnDemandAllocationStrategy.ValueEquals(other.OnDemandAllocationStrategy)
            && OnDemandBaseCapacity.ValueEquals(other.OnDemandBaseCapacity)
            && OnDemandPercentageAboveBaseCapacity.ValueEquals(other.OnDemandPercentageAboveBaseCapacity)
            && SpotAllocationStrategy.ValueEquals(other.SpotAllocationStrategy)
            && SpotInstancePools.ValueEquals(other.SpotInstancePools)
            && SpotMaxPrice.ValueEquals(other.SpotMaxPrice)
            && DistributionSegments.ValueEquals(other.DistributionSegments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OnDemandAllocationStrategy);
        hash.AddValue(OnDemandBaseCapacity);
        hash.AddValue(OnDemandPercentageAboveBaseCapacity);
        hash.AddValue(SpotAllocationStrategy);
        hash.AddValue(SpotInstancePools);
        hash.AddValue(SpotMaxPrice);
        hash.AddValue(DistributionSegments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
