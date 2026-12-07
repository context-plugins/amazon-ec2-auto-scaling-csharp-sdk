using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record CapacityReservationSpecification
{
    /// <summary>
    /// The capacity reservation preference. The following options are available: capacity-reservations-only - Auto Scaling will only launch instances into a Capacity Reservation or Capacity Reservation resource group. If capacity isn't available, instances will fail to launch. capacity-reservations-first - Auto Scaling will try to launch instances into a Capacity Reservation or Capacity Reservation resource group first. If capacity isn't available, instances will run in On-Demand capacity. none - Auto Scaling will not launch instances into a Capacity Reservation. Instances will run in On-Demand capac
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationPreference")]
    public CapacityReservationPreference? CapacityReservationPreference { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationTarget")]
    public CapacityReservationTarget? CapacityReservationTarget { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
