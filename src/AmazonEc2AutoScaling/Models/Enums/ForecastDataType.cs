using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The type of forecast data to get. LoadForecast: The load metric forecast. CapacityForecast: The capacity forecast. ScheduledActionMinCapacity: The minimum capacity for each scheduled scaling action. This data is calculated as the larger of two values: the capacity forecast or the minimum capacity in the scaling instruction. ScheduledActionMaxCapacity: The maximum capacity for each scheduled scaling action. The calculation used is determined by the predictive scaling maximum capacity behavior setting in the scaling instruction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ForecastDataType>))]
public sealed class ForecastDataType : OpenStringEnum<ForecastDataType>
{
    private ForecastDataType(string value) : base(value)
    {
    }

    public static readonly ForecastDataType CapacityForecast = new("CapacityForecast");

    public static readonly ForecastDataType LoadForecast = new("LoadForecast");

    public static readonly ForecastDataType ScheduledActionMinCapacity = new("ScheduledActionMinCapacity");

    public static readonly ForecastDataType ScheduledActionMaxCapacity = new("ScheduledActionMaxCapacity");

    public TResult Match<TResult>(Func<TResult> onCapacityForecast,
        Func<TResult> onLoadForecast,
        Func<TResult> onScheduledActionMinCapacity,
        Func<TResult> onScheduledActionMaxCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityForecast => onCapacityForecast(),
            _ when this == LoadForecast => onLoadForecast(),
            _ when this == ScheduledActionMinCapacity => onScheduledActionMinCapacity(),
            _ when this == ScheduledActionMaxCapacity => onScheduledActionMaxCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityForecast,
        Action onLoadForecast,
        Action onScheduledActionMinCapacity,
        Action onScheduledActionMaxCapacity,
        Action<string> otherwise)
    {
        if (this == CapacityForecast) onCapacityForecast();
        else if (this == LoadForecast) onLoadForecast();
        else if (this == ScheduledActionMinCapacity) onScheduledActionMinCapacity();
        else if (this == ScheduledActionMaxCapacity) onScheduledActionMaxCapacity();
        else otherwise(Value);
    }
}
