using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Indicates whether instance types with instance store volumes are included, excluded, or required. For more information, see Amazon EC2 instance store in the Amazon EC2 User Guide. Default: included
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocalStorage>))]
public sealed class LocalStorage : OpenStringEnum<LocalStorage>
{
    private LocalStorage(string value) : base(value)
    {
    }

    public static readonly LocalStorage Included = new("included");

    public static readonly LocalStorage Excluded = new("excluded");

    public static readonly LocalStorage Required = new("required");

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
