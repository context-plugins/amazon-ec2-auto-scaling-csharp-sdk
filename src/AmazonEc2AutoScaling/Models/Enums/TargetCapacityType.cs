using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TargetCapacityType>))]
public sealed class TargetCapacityType : OpenStringEnum<TargetCapacityType>
{
    private TargetCapacityType(string value) : base(value)
    {
    }

    public static readonly TargetCapacityType OnDemandCapacityReservation = new("on-demand-capacity-reservation");

    public static readonly TargetCapacityType CapacityBlock = new("capacity-block");

    public static readonly TargetCapacityType InterruptibleCapacityReservation = new(
        "interruptible-capacity-reservation");

    public static readonly TargetCapacityType OnDemand = new("on-demand");

    public TResult Match<TResult>(Func<TResult> onOnDemandCapacityReservation,
        Func<TResult> onCapacityBlock,
        Func<TResult> onInterruptibleCapacityReservation,
        Func<TResult> onOnDemand,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemandCapacityReservation => onOnDemandCapacityReservation(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ when this == InterruptibleCapacityReservation => onInterruptibleCapacityReservation(),
            _ when this == OnDemand => onOnDemand(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemandCapacityReservation,
        Action onCapacityBlock,
        Action onInterruptibleCapacityReservation,
        Action onOnDemand,
        Action<string> otherwise)
    {
        if (this == OnDemandCapacityReservation) onOnDemandCapacityReservation();
        else if (this == CapacityBlock) onCapacityBlock();
        else if (this == InterruptibleCapacityReservation) onInterruptibleCapacityReservation();
        else if (this == OnDemand) onOnDemand();
        else otherwise(Value);
    }
}
