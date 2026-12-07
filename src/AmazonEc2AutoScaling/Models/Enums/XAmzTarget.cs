using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources = new(
        "AnyScaleScalingPlannerFrontendService.DescribeScalingPlanResources");

    public TResult Match<TResult>(Func<TResult> onAnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources => onAnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources,
        Action<string> otherwise)
    {
        if (this ==
            AnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources) onAnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources();
        else otherwise(Value);
    }
}
