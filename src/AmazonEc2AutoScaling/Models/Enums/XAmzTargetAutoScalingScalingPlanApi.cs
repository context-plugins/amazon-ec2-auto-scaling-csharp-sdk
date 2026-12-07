using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAutoScalingScalingPlanApi>))]
public sealed class XAmzTargetAutoScalingScalingPlanApi : OpenStringEnum<XAmzTargetAutoScalingScalingPlanApi>
{
    private XAmzTargetAutoScalingScalingPlanApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAutoScalingScalingPlanApi AnyScaleScalingPlannerFrontendServiceCreateScalingPlan = new(
        "AnyScaleScalingPlannerFrontendService.CreateScalingPlan");

    public TResult Match<TResult>(Func<TResult> onAnyScaleScalingPlannerFrontendServiceCreateScalingPlan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AnyScaleScalingPlannerFrontendServiceCreateScalingPlan => onAnyScaleScalingPlannerFrontendServiceCreateScalingPlan(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyScaleScalingPlannerFrontendServiceCreateScalingPlan, Action<string> otherwise)
    {
        if (this ==
            AnyScaleScalingPlannerFrontendServiceCreateScalingPlan) onAnyScaleScalingPlannerFrontendServiceCreateScalingPlan();
        else otherwise(Value);
    }
}
