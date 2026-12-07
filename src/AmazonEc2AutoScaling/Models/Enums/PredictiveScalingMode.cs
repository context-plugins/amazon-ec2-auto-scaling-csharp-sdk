using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The predictive scaling mode. The default value is ForecastAndScale. Otherwise, AWS Auto Scaling forecasts capacity but does not create any scheduled scaling actions based on the capacity forecast.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PredictiveScalingMode>))]
public sealed class PredictiveScalingMode : OpenStringEnum<PredictiveScalingMode>
{
    private PredictiveScalingMode(string value) : base(value)
    {
    }

    public static readonly PredictiveScalingMode ForecastAndScale = new("ForecastAndScale");

    public static readonly PredictiveScalingMode ForecastOnly = new("ForecastOnly");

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
