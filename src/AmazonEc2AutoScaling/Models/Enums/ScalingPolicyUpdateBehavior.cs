using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Controls whether a resource's externally created scaling policies are kept or replaced. The default value is KeepExternalPolicies. If the parameter is set to ReplaceExternalPolicies, any scaling policies that are external to AWS Auto Scaling are deleted and new target tracking scaling policies created. Only valid when configuring dynamic scaling. Condition: The number of existing policies to be replaced must be less than or equal to 50. If there are more than 50 policies to be replaced, AWS Auto Scaling keeps all existing policies and does not create new ones.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScalingPolicyUpdateBehavior>))]
public sealed class ScalingPolicyUpdateBehavior : OpenStringEnum<ScalingPolicyUpdateBehavior>
{
    private ScalingPolicyUpdateBehavior(string value) : base(value)
    {
    }

    public static readonly ScalingPolicyUpdateBehavior KeepExternalPolicies = new("KeepExternalPolicies");

    public static readonly ScalingPolicyUpdateBehavior ReplaceExternalPolicies = new("ReplaceExternalPolicies");

    public TResult Match<TResult>(Func<TResult> onKeepExternalPolicies,
        Func<TResult> onReplaceExternalPolicies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeepExternalPolicies => onKeepExternalPolicies(),
            _ when this == ReplaceExternalPolicies => onReplaceExternalPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeepExternalPolicies, Action onReplaceExternalPolicies, Action<string> otherwise)
    {
        if (this == KeepExternalPolicies) onKeepExternalPolicies();
        else if (this == ReplaceExternalPolicies) onReplaceExternalPolicies();
        else otherwise(Value);
    }
}
