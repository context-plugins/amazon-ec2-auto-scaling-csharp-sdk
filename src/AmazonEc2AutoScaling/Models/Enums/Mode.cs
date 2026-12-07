using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The predictive scaling mode. Defaults to ForecastOnly if not specified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode ForecastAndScale = new("ForecastAndScale");

    public static readonly Mode ForecastOnly = new("ForecastOnly");

    public TResult Match<TResult>(Func<TResult> onForecastAndScale,
        Func<TResult> onForecastOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ForecastAndScale => onForecastAndScale(),
            _ when this == ForecastOnly => onForecastOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onForecastAndScale, Action onForecastOnly, Action<string> otherwise)
    {
        if (this == ForecastAndScale) onForecastAndScale();
        else if (this == ForecastOnly) onForecastOnly();
        else otherwise(Value);
    }
}
