using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The capacity reservation preference. The following options are available: capacity-reservations-only - Auto Scaling will only launch instances into a Capacity Reservation or Capacity Reservation resource group. If capacity isn't available, instances will fail to launch. capacity-reservations-first - Auto Scaling will try to launch instances into a Capacity Reservation or Capacity Reservation resource group first. If capacity isn't available, instances will run in On-Demand capacity. none - Auto Scaling will not launch instances into a Capacity Reservation. Instances will run in On-Demand capac
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityReservationPreference>))]
public sealed class CapacityReservationPreference : OpenStringEnum<CapacityReservationPreference>
{
    private CapacityReservationPreference(string value) : base(value)
    {
    }

    public static readonly CapacityReservationPreference CapacityReservationsOnly = new("capacity-reservations-only");

    public static readonly CapacityReservationPreference CapacityReservationsFirst = new("capacity-reservations-first");

    public static readonly CapacityReservationPreference None = new("none");

    public static readonly CapacityReservationPreference Default = new("default");

    public TResult Match<TResult>(Func<TResult> onCapacityReservationsOnly,
        Func<TResult> onCapacityReservationsFirst,
        Func<TResult> onNone,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityReservationsOnly => onCapacityReservationsOnly(),
            _ when this == CapacityReservationsFirst => onCapacityReservationsFirst(),
            _ when this == None => onNone(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityReservationsOnly,
        Action onCapacityReservationsFirst,
        Action onNone,
        Action onDefault,
        Action<string> otherwise)
    {
        if (this == CapacityReservationsOnly) onCapacityReservationsOnly();
        else if (this == CapacityReservationsFirst) onCapacityReservationsFirst();
        else if (this == None) onNone();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
