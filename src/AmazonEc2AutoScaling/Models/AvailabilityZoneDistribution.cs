using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record AvailabilityZoneDistribution
{
    /// <summary>
    /// If launches fail in an Availability Zone, the following strategies are available. The default is balanced-best-effort. balanced-only - If launches fail in an Availability Zone, Auto Scaling will continue to attempt to launch in the unhealthy zone to preserve a balanced distribution. balanced-best-effort - If launches fail in an Availability Zone, Auto Scaling will attempt to launch in another healthy Availability Zone instead. reservations-then-balanced - Auto Scaling will first attempt to launch into your Capacity Reservations, and then balance any remaining capacity across healthy Availabili
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityDistributionStrategy")]
    public CapacityDistributionStrategy? CapacityDistributionStrategy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
