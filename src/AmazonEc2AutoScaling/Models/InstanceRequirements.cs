using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record InstanceRequirements
{
    [JsonPropertyName("VCpuCount")]
    public required VCpuCountRequest VCpuCount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("MemoryMiB")]
    public required MemoryMiBRequest MemoryMiB
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lists which specific CPU manufacturers to include. For instance types with Intel CPUs, specify intel. For instance types with AMD CPUs, specify amd. For instance types with Amazon Web Services CPUs, specify amazon-web-services. For instance types with Apple CPUs, specify apple. Don't confuse the CPU hardware manufacturer with the CPU hardware architecture. Instances will be launched with a compatible CPU architecture based on the Amazon Machine Image (AMI) that you specify in your launch template. Default: Any manufacturer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CpuManufacturers")]
    public IReadOnlyList<CpuManufacturer>? CpuManufacturers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryGiBPerVCpu")]
    public MemoryGiBPerVCpuRequest? MemoryGiBPerVCpu { get; init; }

    /// <summary>
    /// The instance types to exclude. You can use strings with one or more wild cards, represented by an asterisk (*), to exclude an instance family, type, size, or generation. The following are examples: m5.8xlarge, c5*.*, m5a.*, r*, *3*. For example, if you specify c5*, you are excluding the entire C5 instance family, which includes all C5a and C5n instance types. If you specify m5a.*, Amazon EC2 Auto Scaling will exclude all the M5a instance types, but not the M5n instance types. If you specify ExcludedInstanceTypes, you can't specify AllowedInstanceTypes. Default: No excluded instance types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludedInstanceTypes")]
    public IReadOnlyList<string>? ExcludedInstanceTypes { get; init; }

    /// <summary>
    /// Indicates whether current or previous generation instance types are included. For current generation instance types, specify current. The current generation includes EC2 instance types currently recommended for use. This typically includes the latest two to three generations in each instance family. For more information, see Instance types in the Amazon EC2 User Guide. For previous generation instance types, specify previous. Default: Any current or previous generation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGenerations")]
    public IReadOnlyList<InstanceGeneration>? InstanceGenerations { get; init; }

    /// <summary>
    /// [Price protection] The price protection threshold for Spot Instances, as a percentage higher than an identified Spot price. The identified Spot price is the price of the lowest priced current generation C, M, or R instance type with your specified attributes. If no current generation C, M, or R instance type matches your attributes, then the identified price is from either the lowest priced current generation instance types or, failing that, the lowest priced previous generation instance types that match your attributes. When Amazon EC2 Auto Scaling selects instance types with your attributes,
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotMaxPricePercentageOverLowestPrice")]
    public int? SpotMaxPricePercentageOverLowestPrice { get; init; }

    /// <summary>
    /// [Price protection] The price protection threshold for Spot Instances, as a percentage of an identified On-Demand price. The identified On-Demand price is the price of the lowest priced current generation C, M, or R instance type with your specified attributes. If no current generation C, M, or R instance type matches your attributes, then the identified price is from either the lowest priced current generation instance types or, failing that, the lowest priced previous generation instance types that match your attributes. When Amazon EC2 Auto Scaling selects instance types with your attributes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSpotPriceAsPercentageOfOptimalOnDemandPrice")]
    public int? MaxSpotPriceAsPercentageOfOptimalOnDemandPrice { get; init; }

    /// <summary>
    /// [Price protection] The price protection threshold for On-Demand Instances, as a percentage higher than an identified On-Demand price. The identified On-Demand price is the price of the lowest priced current generation C, M, or R instance type with your specified attributes. If no current generation C, M, or R instance type matches your attributes, then the identified price is from either the lowest priced current generation instance types or, failing that, the lowest priced previous generation instance types that match your attributes. When Amazon EC2 Auto Scaling selects instance types with y
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandMaxPricePercentageOverLowestPrice")]
    public int? OnDemandMaxPricePercentageOverLowestPrice { get; init; }

    /// <summary>
    /// Indicates whether bare metal instance types are included, excluded, or required. Default: excluded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BareMetal")]
    public BareMetal? BareMetal { get; init; }

    /// <summary>
    /// Indicates whether burstable performance instance types are included, excluded, or required. For more information, see Burstable performance instances in the Amazon EC2 User Guide. Default: excluded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BurstablePerformance")]
    public BurstablePerformance? BurstablePerformance { get; init; }

    /// <summary>
    /// Indicates whether instance types must provide On-Demand Instance hibernation support. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireHibernateSupport")]
    public bool? RequireHibernateSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceCount")]
    public NetworkInterfaceCountRequest? NetworkInterfaceCount { get; init; }

    /// <summary>
    /// Indicates whether instance types with instance store volumes are included, excluded, or required. For more information, see Amazon EC2 instance store in the Amazon EC2 User Guide. Default: included
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalStorage")]
    public LocalStorage? LocalStorage { get; init; }

    /// <summary>
    /// Indicates the type of local storage that is required. For instance types with hard disk drive (HDD) storage, specify hdd. For instance types with solid state drive (SSD) storage, specify ssd. Default: Any local storage type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalStorageTypes")]
    public IReadOnlyList<LocalStorageType>? LocalStorageTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalLocalStorageGB")]
    public TotalLocalStorageGbRequest? TotalLocalStorageGb { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineEbsBandwidthMbps")]
    public BaselineEbsBandwidthMbpsRequest? BaselineEbsBandwidthMbps { get; init; }

    /// <summary>
    /// Lists the accelerator types that must be on an instance type. For instance types with GPU accelerators, specify gpu. For instance types with FPGA accelerators, specify fpga. For instance types with inference accelerators, specify inference. Default: Any accelerator type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorTypes")]
    public IReadOnlyList<AcceleratorType>? AcceleratorTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorCount")]
    public AcceleratorCountRequest? AcceleratorCount { get; init; }

    /// <summary>
    /// Indicates whether instance types must have accelerators by specific manufacturers. For instance types with NVIDIA devices, specify nvidia. For instance types with AMD devices, specify amd. For instance types with Amazon Web Services devices, specify amazon-web-services. For instance types with Xilinx devices, specify xilinx. Default: Any manufacturer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorManufacturers")]
    public IReadOnlyList<AcceleratorManufacturer>? AcceleratorManufacturers { get; init; }

    /// <summary>
    /// Lists the accelerators that must be on an instance type. For instance types with NVIDIA A100 GPUs, specify a100. For instance types with NVIDIA V100 GPUs, specify v100. For instance types with NVIDIA K80 GPUs, specify k80. For instance types with NVIDIA T4 GPUs, specify t4. For instance types with NVIDIA M60 GPUs, specify m60. For instance types with AMD Radeon Pro V520 GPUs, specify radeon-pro-v520. For instance types with Xilinx VU9P FPGAs, specify vu9p. Default: Any accelerator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorNames")]
    public IReadOnlyList<AcceleratorName>? AcceleratorNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorTotalMemoryMiB")]
    public AcceleratorTotalMemoryMiBRequest? AcceleratorTotalMemoryMiB { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBandwidthGbps")]
    public NetworkBandwidthGbpsRequest? NetworkBandwidthGbps { get; init; }

    /// <summary>
    /// The instance types to apply your specified attributes against. All other instance types are ignored, even if they match your specified attributes. You can use strings with one or more wild cards, represented by an asterisk (*), to allow an instance type, size, or generation. The following are examples: m5.8xlarge, c5*.*, m5a.*, r*, *3*. For example, if you specify c5*, Amazon EC2 Auto Scaling will allow the entire C5 instance family, which includes all C5a and C5n instance types. If you specify m5a.*, Amazon EC2 Auto Scaling will allow all the M5a instance types, but not the M5n instance types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedInstanceTypes")]
    public IReadOnlyList<string>? AllowedInstanceTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselinePerformanceFactors")]
    public BaselinePerformanceFactorsRequest? BaselinePerformanceFactors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceRequirements? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VCpuCount.ValueEquals(other.VCpuCount)
            && MemoryMiB.ValueEquals(other.MemoryMiB)
            && CpuManufacturers.ValueEquals(other.CpuManufacturers)
            && MemoryGiBPerVCpu.ValueEquals(other.MemoryGiBPerVCpu)
            && ExcludedInstanceTypes.ValueEquals(other.ExcludedInstanceTypes)
            && InstanceGenerations.ValueEquals(other.InstanceGenerations)
            && SpotMaxPricePercentageOverLowestPrice.ValueEquals(other.SpotMaxPricePercentageOverLowestPrice)
            && MaxSpotPriceAsPercentageOfOptimalOnDemandPrice.ValueEquals(
                other.MaxSpotPriceAsPercentageOfOptimalOnDemandPrice)
            && OnDemandMaxPricePercentageOverLowestPrice.ValueEquals(other.OnDemandMaxPricePercentageOverLowestPrice)
            && BareMetal.ValueEquals(other.BareMetal)
            && BurstablePerformance.ValueEquals(other.BurstablePerformance)
            && RequireHibernateSupport.ValueEquals(other.RequireHibernateSupport)
            && NetworkInterfaceCount.ValueEquals(other.NetworkInterfaceCount)
            && LocalStorage.ValueEquals(other.LocalStorage)
            && LocalStorageTypes.ValueEquals(other.LocalStorageTypes)
            && TotalLocalStorageGb.ValueEquals(other.TotalLocalStorageGb)
            && BaselineEbsBandwidthMbps.ValueEquals(other.BaselineEbsBandwidthMbps)
            && AcceleratorTypes.ValueEquals(other.AcceleratorTypes)
            && AcceleratorCount.ValueEquals(other.AcceleratorCount)
            && AcceleratorManufacturers.ValueEquals(other.AcceleratorManufacturers)
            && AcceleratorNames.ValueEquals(other.AcceleratorNames)
            && AcceleratorTotalMemoryMiB.ValueEquals(other.AcceleratorTotalMemoryMiB)
            && NetworkBandwidthGbps.ValueEquals(other.NetworkBandwidthGbps)
            && AllowedInstanceTypes.ValueEquals(other.AllowedInstanceTypes)
            && BaselinePerformanceFactors.ValueEquals(other.BaselinePerformanceFactors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VCpuCount);
        hash.AddValue(MemoryMiB);
        hash.AddValue(CpuManufacturers);
        hash.AddValue(MemoryGiBPerVCpu);
        hash.AddValue(ExcludedInstanceTypes);
        hash.AddValue(InstanceGenerations);
        hash.AddValue(SpotMaxPricePercentageOverLowestPrice);
        hash.AddValue(MaxSpotPriceAsPercentageOfOptimalOnDemandPrice);
        hash.AddValue(OnDemandMaxPricePercentageOverLowestPrice);
        hash.AddValue(BareMetal);
        hash.AddValue(BurstablePerformance);
        hash.AddValue(RequireHibernateSupport);
        hash.AddValue(NetworkInterfaceCount);
        hash.AddValue(LocalStorage);
        hash.AddValue(LocalStorageTypes);
        hash.AddValue(TotalLocalStorageGb);
        hash.AddValue(BaselineEbsBandwidthMbps);
        hash.AddValue(AcceleratorTypes);
        hash.AddValue(AcceleratorCount);
        hash.AddValue(AcceleratorManufacturers);
        hash.AddValue(AcceleratorNames);
        hash.AddValue(AcceleratorTotalMemoryMiB);
        hash.AddValue(NetworkBandwidthGbps);
        hash.AddValue(AllowedInstanceTypes);
        hash.AddValue(BaselinePerformanceFactors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
