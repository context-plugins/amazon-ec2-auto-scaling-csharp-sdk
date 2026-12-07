using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Defines the behavior that should be applied if the forecast capacity approaches or exceeds the maximum capacity specified for the resource. The default value is SetForecastCapacityToMaxCapacity. The following are possible values: SetForecastCapacityToMaxCapacity - AWS Auto Scaling cannot scale resource capacity higher than the maximum capacity. The maximum capacity is enforced as a hard limit. SetMaxCapacityToForecastCapacity - AWS Auto Scaling may scale resource capacity higher than the maximum capacity to equal but not exceed forecast capacity. SetMaxCapacityAboveForecastCapacity - AWS Auto
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PredictiveScalingMaxCapacityBehavior>))]
public sealed class PredictiveScalingMaxCapacityBehavior : OpenStringEnum<PredictiveScalingMaxCapacityBehavior>
{
    private PredictiveScalingMaxCapacityBehavior(string value) : base(value)
    {
    }

    public static readonly PredictiveScalingMaxCapacityBehavior SetForecastCapacityToMaxCapacity = new(
        "SetForecastCapacityToMaxCapacity");

    public static readonly PredictiveScalingMaxCapacityBehavior SetMaxCapacityToForecastCapacity = new(
        "SetMaxCapacityToForecastCapacity");

    public static readonly PredictiveScalingMaxCapacityBehavior SetMaxCapacityAboveForecastCapacity = new(
        "SetMaxCapacityAboveForecastCapacity");

    public TResult Match<TResult>(Func<TResult> onSetForecastCapacityToMaxCapacity,
        Func<TResult> onSetMaxCapacityToForecastCapacity,
        Func<TResult> onSetMaxCapacityAboveForecastCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SetForecastCapacityToMaxCapacity => onSetForecastCapacityToMaxCapacity(),
            _ when this == SetMaxCapacityToForecastCapacity => onSetMaxCapacityToForecastCapacity(),
            _ when this == SetMaxCapacityAboveForecastCapacity => onSetMaxCapacityAboveForecastCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onSetForecastCapacityToMaxCapacity,
        Action onSetMaxCapacityToForecastCapacity,
        Action onSetMaxCapacityAboveForecastCapacity,
        Action<string> otherwise)
    {
        if (this == SetForecastCapacityToMaxCapacity) onSetForecastCapacityToMaxCapacity();
        else if (this == SetMaxCapacityToForecastCapacity) onSetMaxCapacityToForecastCapacity();
        else if (this == SetMaxCapacityAboveForecastCapacity) onSetMaxCapacityAboveForecastCapacity();
        else otherwise(Value);
    }
}
