using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Indicates whether bare metal instance types are included, excluded, or required. Default: excluded
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BareMetal>))]
public sealed class BareMetal : OpenStringEnum<BareMetal>
{
    private BareMetal(string value) : base(value)
    {
    }

    public static readonly BareMetal Included = new("included");

    public static readonly BareMetal Excluded = new("excluded");

    public static readonly BareMetal Required = new("required");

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
