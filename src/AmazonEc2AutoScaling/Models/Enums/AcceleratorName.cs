using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AcceleratorName>))]
public sealed class AcceleratorName : OpenStringEnum<AcceleratorName>
{
    private AcceleratorName(string value) : base(value)
    {
    }

    public static readonly AcceleratorName A100 = new("a100");

    public static readonly AcceleratorName V100 = new("v100");

    public static readonly AcceleratorName K80 = new("k80");

    public static readonly AcceleratorName T4 = new("t4");

    public static readonly AcceleratorName M60 = new("m60");

    public static readonly AcceleratorName RadeonProV520 = new("radeon-pro-v520");

    public static readonly AcceleratorName Vu9P = new("vu9p");

    public TResult Match<TResult>(Func<TResult> onA100,
        Func<TResult> onV100,
        Func<TResult> onK80,
        Func<TResult> onT4,
        Func<TResult> onM60,
        Func<TResult> onRadeonProV520,
        Func<TResult> onVu9P,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == A100 => onA100(),
            _ when this == V100 => onV100(),
            _ when this == K80 => onK80(),
            _ when this == T4 => onT4(),
            _ when this == M60 => onM60(),
            _ when this == RadeonProV520 => onRadeonProV520(),
            _ when this == Vu9P => onVu9P(),
            _ => otherwise(Value)
        };

    public void Match(Action onA100,
        Action onV100,
        Action onK80,
        Action onT4,
        Action onM60,
        Action onRadeonProV520,
        Action onVu9P,
        Action<string> otherwise)
    {
        if (this == A100) onA100();
        else if (this == V100) onV100();
        else if (this == K80) onK80();
        else if (this == T4) onT4();
        else if (this == M60) onM60();
        else if (this == RadeonProV520) onRadeonProV520();
        else if (this == Vu9P) onVu9P();
        else otherwise(Value);
    }
}
