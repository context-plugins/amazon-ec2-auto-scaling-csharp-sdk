using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteScalingPlan>))]
public sealed class XAmzTargetDeleteScalingPlan : OpenStringEnum<XAmzTargetDeleteScalingPlan>
{
    private XAmzTargetDeleteScalingPlan(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteScalingPlan AnyScaleScalingPlannerFrontendServiceDeleteScalingPlan = new(
        "AnyScaleScalingPlannerFrontendService.DeleteScalingPlan");

    public TResult Match<TResult>(Func<TResult> onAnyScaleScalingPlannerFrontendServiceDeleteScalingPlan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AnyScaleScalingPlannerFrontendServiceDeleteScalingPlan => onAnyScaleScalingPlannerFrontendServiceDeleteScalingPlan(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyScaleScalingPlannerFrontendServiceDeleteScalingPlan, Action<string> otherwise)
    {
        if (this ==
            AnyScaleScalingPlannerFrontendServiceDeleteScalingPlan) onAnyScaleScalingPlannerFrontendServiceDeleteScalingPlan();
        else otherwise(Value);
    }
}
