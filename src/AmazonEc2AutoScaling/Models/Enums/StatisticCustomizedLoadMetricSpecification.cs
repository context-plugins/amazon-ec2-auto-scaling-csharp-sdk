using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The statistic of the metric. The only valid value is Sum.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatisticCustomizedLoadMetricSpecification>))]
public sealed class StatisticCustomizedLoadMetricSpecification : OpenStringEnum<StatisticCustomizedLoadMetricSpecification>
{
    private StatisticCustomizedLoadMetricSpecification(string value) : base(value)
    {
    }

    public static readonly StatisticCustomizedLoadMetricSpecification Average = new("Average");

    public static readonly StatisticCustomizedLoadMetricSpecification Minimum = new("Minimum");

    public static readonly StatisticCustomizedLoadMetricSpecification Maximum = new("Maximum");

    public static readonly StatisticCustomizedLoadMetricSpecification SampleCount = new("SampleCount");

    public static readonly StatisticCustomizedLoadMetricSpecification Sum = new("Sum");

    public TResult Match<TResult>(Func<TResult> onAverage,
        Func<TResult> onMinimum,
        Func<TResult> onMaximum,
        Func<TResult> onSampleCount,
        Func<TResult> onSum,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Average => onAverage(),
            _ when this == Minimum => onMinimum(),
            _ when this == Maximum => onMaximum(),
            _ when this == SampleCount => onSampleCount(),
            _ when this == Sum => onSum(),
            _ => otherwise(Value)
        };

    public void Match(Action onAverage,
        Action onMinimum,
        Action onMaximum,
        Action onSampleCount,
        Action onSum,
        Action<string> otherwise)
    {
        if (this == Average) onAverage();
        else if (this == Minimum) onMinimum();
        else if (this == Maximum) onMaximum();
        else if (this == SampleCount) onSampleCount();
        else if (this == Sum) onSum();
        else otherwise(Value);
    }
}
