using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateScalingPlan>))]
public sealed class XAmzTargetUpdateScalingPlan : OpenStringEnum<XAmzTargetUpdateScalingPlan>
{
    private XAmzTargetUpdateScalingPlan(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateScalingPlan AnyScaleScalingPlannerFrontendServiceUpdateScalingPlan = new(
        "AnyScaleScalingPlannerFrontendService.UpdateScalingPlan");

    public TResult Match<TResult>(Func<TResult> onAnyScaleScalingPlannerFrontendServiceUpdateScalingPlan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AnyScaleScalingPlannerFrontendServiceUpdateScalingPlan => onAnyScaleScalingPlannerFrontendServiceUpdateScalingPlan(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyScaleScalingPlannerFrontendServiceUpdateScalingPlan, Action<string> otherwise)
    {
        if (this ==
            AnyScaleScalingPlannerFrontendServiceUpdateScalingPlan) onAnyScaleScalingPlannerFrontendServiceUpdateScalingPlan();
        else otherwise(Value);
    }
}
