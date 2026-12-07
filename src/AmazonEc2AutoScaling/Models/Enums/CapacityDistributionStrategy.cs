using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// If launches fail in an Availability Zone, the following strategies are available. The default is balanced-best-effort. balanced-only - If launches fail in an Availability Zone, Auto Scaling will continue to attempt to launch in the unhealthy zone to preserve a balanced distribution. balanced-best-effort - If launches fail in an Availability Zone, Auto Scaling will attempt to launch in another healthy Availability Zone instead. reservations-then-balanced - Auto Scaling will first attempt to launch into your Capacity Reservations, and then balance any remaining capacity across healthy Availabili
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityDistributionStrategy>))]
public sealed class CapacityDistributionStrategy : OpenStringEnum<CapacityDistributionStrategy>
{
    private CapacityDistributionStrategy(string value) : base(value)
    {
    }

    public static readonly CapacityDistributionStrategy BalancedOnly = new("balanced-only");

    public static readonly CapacityDistributionStrategy BalancedBestEffort = new("balanced-best-effort");

    public static readonly CapacityDistributionStrategy ReservationsThenBalanced = new("reservations-then-balanced");

    public TResult Match<TResult>(Func<TResult> onBalancedOnly,
        Func<TResult> onBalancedBestEffort,
        Func<TResult> onReservationsThenBalanced,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BalancedOnly => onBalancedOnly(),
            _ when this == BalancedBestEffort => onBalancedBestEffort(),
            _ when this == ReservationsThenBalanced => onReservationsThenBalanced(),
            _ => otherwise(Value)
        };

    public void Match(Action onBalancedOnly,
        Action onBalancedBestEffort,
        Action onReservationsThenBalanced,
        Action<string> otherwise)
    {
        if (this == BalancedOnly) onBalancedOnly();
        else if (this == BalancedBestEffort) onBalancedBestEffort();
        else if (this == ReservationsThenBalanced) onReservationsThenBalanced();
        else otherwise(Value);
    }
}
