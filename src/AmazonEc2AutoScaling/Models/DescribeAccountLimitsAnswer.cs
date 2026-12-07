using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record DescribeAccountLimitsAnswer
{
    /// <summary>
    /// The maximum number of groups allowed for your account. The default is 200 groups per Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxNumberOfAutoScalingGroups")]
    public int? MaxNumberOfAutoScalingGroups { get; init; }

    /// <summary>
    /// The maximum number of launch configurations allowed for your account. The default is 200 launch configurations per Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxNumberOfLaunchConfigurations")]
    public int? MaxNumberOfLaunchConfigurations { get; init; }

    /// <summary>
    /// The current number of groups for your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfAutoScalingGroups")]
    public int? NumberOfAutoScalingGroups { get; init; }

    /// <summary>
    /// The current number of launch configurations for your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfLaunchConfigurations")]
    public int? NumberOfLaunchConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
