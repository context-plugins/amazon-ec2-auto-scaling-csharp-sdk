using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InstanceGeneration>))]
public sealed class InstanceGeneration : OpenStringEnum<InstanceGeneration>
{
    private InstanceGeneration(string value) : base(value)
    {
    }

    public static readonly InstanceGeneration Current = new("current");

    public static readonly InstanceGeneration Previous = new("previous");

    public TResult Match<TResult>(Func<TResult> onCurrent, Func<TResult> onPrevious, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Current => onCurrent(),
            _ when this == Previous => onPrevious(),
            _ => otherwise(Value)
        };

    public void Match(Action onCurrent, Action onPrevious, Action<string> otherwise)
    {
        if (this == Current) onCurrent();
        else if (this == Previous) onPrevious();
        else otherwise(Value);
    }
}
