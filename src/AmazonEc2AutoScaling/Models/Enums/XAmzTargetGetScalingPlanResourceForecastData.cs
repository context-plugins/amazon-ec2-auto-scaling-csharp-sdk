using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetScalingPlanResourceForecastData>))]
public sealed class XAmzTargetGetScalingPlanResourceForecastData : OpenStringEnum<XAmzTargetGetScalingPlanResourceForecastData>
{
    private XAmzTargetGetScalingPlanResourceForecastData(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetScalingPlanResourceForecastData AnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData = new(
        "AnyScaleScalingPlannerFrontendService.GetScalingPlanResourceForecastData");

    public TResult Match<TResult>(Func<TResult> onAnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData => onAnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData,
        Action<string> otherwise)
    {
        if (this ==
            AnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData) onAnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData();
        else otherwise(Value);
    }
}
