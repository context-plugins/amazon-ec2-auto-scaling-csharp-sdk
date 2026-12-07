using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Indicates whether burstable performance instance types are included, excluded, or required. For more information, see Burstable performance instances in the Amazon EC2 User Guide. Default: excluded
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BurstablePerformance>))]
public sealed class BurstablePerformance : OpenStringEnum<BurstablePerformance>
{
    private BurstablePerformance(string value) : base(value)
    {
    }

    public static readonly BurstablePerformance Included = new("included");

    public static readonly BurstablePerformance Excluded = new("excluded");

    public static readonly BurstablePerformance Required = new("required");

    public TResult Match<TResult>(Func<TResult> onIncluded,
        Func<TResult> onExcluded,
        Func<TResult> onRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Included => onIncluded(),
            _ when this == Excluded => onExcluded(),
            _ when this == Required => onRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncluded, Action onExcluded, Action onRequired, Action<string> otherwise)
    {
        if (this == Included) onIncluded();
        else if (this == Excluded) onExcluded();
        else if (this == Required) onRequired();
        else otherwise(Value);
    }
}
