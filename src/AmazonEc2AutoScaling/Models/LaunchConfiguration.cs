using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record LaunchConfiguration
{
    /// <summary>
    /// The name of the launch configuration.
    /// </summary>
    [JsonPropertyName("LaunchConfigurationName")]
    public required string LaunchConfigurationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the launch configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchConfigurationARN")]
    public string? LaunchConfigurationArn { get; init; }

    /// <summary>
    /// The ID of the Amazon Machine Image (AMI) to use to launch your EC2 instances. For more information, see Find a Linux AMI in the Amazon EC2 User Guide.
    /// </summary>
    [JsonPropertyName("ImageId")]
    public required string ImageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the key pair. For more information, see Amazon EC2 key pairs and Amazon EC2 instances in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyName")]
    public string? KeyName { get; init; }

    /// <summary>
    /// A list that contains the security groups to assign to the instances in the Auto Scaling group. For more information, see Control traffic to your Amazon Web Services resources using security groups in the Amazon Virtual Private Cloud User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    /// <summary>
    /// Available for backward compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassicLinkVPCId")]
    public string? ClassicLinkVpcId { get; init; }

    /// <summary>
    /// Available for backward compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassicLinkVPCSecurityGroups")]
    public IReadOnlyList<string>? ClassicLinkVpcSecurityGroups { get; init; }

    /// <summary>
    /// The user data to make available to the launched EC2 instances. For more information, see Instance metadata and user data in the Amazon EC2 User Guide. If you are using a command line tool, base64-encoding is performed for you, and you can load the text from a file. Otherwise, you must provide base64-encoded text. User data is limited to 16 KB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public string? UserData { get; init; }

    /// <summary>
    /// The instance type for the instances. For information about available instance types, see Available instance types in the Amazon EC2 User Guide.
    /// </summary>
    [JsonPropertyName("InstanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the kernel associated with the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public string? KernelId { get; init; }

    /// <summary>
    /// The ID of the RAM disk associated with the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public string? RamdiskId { get; init; }

    /// <summary>
    /// The block device mapping entries that define the block devices to attach to the instances at launch. By default, the block devices specified in the block device mapping for the AMI are used. For more information, see Block device mappings in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<BlockDeviceMapping>? BlockDeviceMappings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMonitoring")]
    public InstanceMonitoring? InstanceMonitoring { get; init; }

    /// <summary>
    /// The maximum hourly price to be paid for any Spot Instance launched to fulfill the request. Spot Instances are launched when the price you specify exceeds the current Spot price. For more information, see Requesting Spot Instances for fault-tolerant and flexible applications in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotPrice")]
    public string? SpotPrice { get; init; }

    /// <summary>
    /// The name or the Amazon Resource Name (ARN) of the instance profile associated with the IAM role for the instance. The instance profile contains the IAM role. For more information, see IAM role for applications that run on Amazon EC2 instances in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public string? IamInstanceProfile { get; init; }

    /// <summary>
    /// The creation date and time for the launch configuration.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// Specifies whether the launch configuration is optimized for EBS I/O (true) or not (false). For more information, see Amazon EBS-optimized instances in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    /// <summary>
    /// Specifies whether to assign a public IPv4 address to the group's instances. If the instance is launched into a default subnet, the default is to assign a public IPv4 address, unless you disabled the option to assign a public IPv4 address on the subnet. If the instance is launched into a nondefault subnet, the default is not to assign a public IPv4 address, unless you enabled the option to assign a public IPv4 address on the subnet. For more information, see Provide network connectivity for your Auto Scaling instances using Amazon VPC in the Amazon EC2 Auto Scaling User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatePublicIpAddress")]
    public bool? AssociatePublicIpAddress { get; init; }

    /// <summary>
    /// The tenancy of the instance, either default or dedicated. An instance with dedicated tenancy runs on isolated, single-tenant hardware and can only be launched into a VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementTenancy")]
    public string? PlacementTenancy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetadataOptions")]
    public InstanceMetadataOptions? MetadataOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LaunchConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LaunchConfigurationName.ValueEquals(other.LaunchConfigurationName)
            && LaunchConfigurationArn.ValueEquals(other.LaunchConfigurationArn)
            && ImageId.ValueEquals(other.ImageId)
            && KeyName.ValueEquals(other.KeyName)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && ClassicLinkVpcId.ValueEquals(other.ClassicLinkVpcId)
            && ClassicLinkVpcSecurityGroups.ValueEquals(other.ClassicLinkVpcSecurityGroups)
            && UserData.ValueEquals(other.UserData)
            && InstanceType.ValueEquals(other.InstanceType)
            && KernelId.ValueEquals(other.KernelId)
            && RamdiskId.ValueEquals(other.RamdiskId)
            && BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && InstanceMonitoring.ValueEquals(other.InstanceMonitoring)
            && SpotPrice.ValueEquals(other.SpotPrice)
            && IamInstanceProfile.ValueEquals(other.IamInstanceProfile)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && AssociatePublicIpAddress.ValueEquals(other.AssociatePublicIpAddress)
            && PlacementTenancy.ValueEquals(other.PlacementTenancy)
            && MetadataOptions.ValueEquals(other.MetadataOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LaunchConfigurationName);
        hash.AddValue(LaunchConfigurationArn);
        hash.AddValue(ImageId);
        hash.AddValue(KeyName);
        hash.AddValue(SecurityGroups);
        hash.AddValue(ClassicLinkVpcId);
        hash.AddValue(ClassicLinkVpcSecurityGroups);
        hash.AddValue(UserData);
        hash.AddValue(InstanceType);
        hash.AddValue(KernelId);
        hash.AddValue(RamdiskId);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(InstanceMonitoring);
        hash.AddValue(SpotPrice);
        hash.AddValue(IamInstanceProfile);
        hash.AddValue(CreatedTime);
        hash.AddValue(EbsOptimized);
        hash.AddValue(AssociatePublicIpAddress);
        hash.AddValue(PlacementTenancy);
        hash.AddValue(MetadataOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
