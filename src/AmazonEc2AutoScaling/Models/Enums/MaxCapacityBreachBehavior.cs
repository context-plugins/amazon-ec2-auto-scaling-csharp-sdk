using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Defines the behavior that should be applied if the forecast capacity approaches or exceeds the maximum capacity of the Auto Scaling group. Defaults to HonorMaxCapacity if not specified. The following are possible values: HonorMaxCapacity - Amazon EC2 Auto Scaling can't increase the maximum capacity of the group when the forecast capacity is close to or exceeds the maximum capacity. IncreaseMaxCapacity - Amazon EC2 Auto Scaling can increase the maximum capacity of the group when the forecast capacity is close to or exceeds the maximum capacity. The upper limit is determined by the forecasted ca
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaxCapacityBreachBehavior>))]
public sealed class MaxCapacityBreachBehavior : OpenStringEnum<MaxCapacityBreachBehavior>
{
    private MaxCapacityBreachBehavior(string value) : base(value)
    {
    }

    public static readonly MaxCapacityBreachBehavior HonorMaxCapacity = new("HonorMaxCapacity");

    public static readonly MaxCapacityBreachBehavior IncreaseMaxCapacity = new("IncreaseMaxCapacity");

    public TResult Match<TResult>(Func<TResult> onHonorMaxCapacity,
        Func<TResult> onIncreaseMaxCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HonorMaxCapacity => onHonorMaxCapacity(),
            _ when this == IncreaseMaxCapacity => onIncreaseMaxCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onHonorMaxCapacity, Action onIncreaseMaxCapacity, Action<string> otherwise)
    {
        if (this == HonorMaxCapacity) onHonorMaxCapacity();
        else if (this == IncreaseMaxCapacity) onIncreaseMaxCapacity();
        else otherwise(Value);
    }
}
