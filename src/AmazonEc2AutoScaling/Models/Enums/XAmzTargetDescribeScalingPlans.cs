using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeScalingPlans>))]
public sealed class XAmzTargetDescribeScalingPlans : OpenStringEnum<XAmzTargetDescribeScalingPlans>
{
    private XAmzTargetDescribeScalingPlans(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeScalingPlans AnyScaleScalingPlannerFrontendServiceDescribeScalingPlans = new(
        "AnyScaleScalingPlannerFrontendService.DescribeScalingPlans");

    public TResult Match<TResult>(Func<TResult> onAnyScaleScalingPlannerFrontendServiceDescribeScalingPlans,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AnyScaleScalingPlannerFrontendServiceDescribeScalingPlans => onAnyScaleScalingPlannerFrontendServiceDescribeScalingPlans(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyScaleScalingPlannerFrontendServiceDescribeScalingPlans, Action<string> otherwise)
    {
        if (this ==
            AnyScaleScalingPlannerFrontendServiceDescribeScalingPlans) onAnyScaleScalingPlannerFrontendServiceDescribeScalingPlans();
        else otherwise(Value);
    }
}
