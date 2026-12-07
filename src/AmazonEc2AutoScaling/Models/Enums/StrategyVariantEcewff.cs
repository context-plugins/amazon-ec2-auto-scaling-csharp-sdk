using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The strategy to use for the instance refresh. The default value is Rolling.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StrategyVariantEcewff>))]
public sealed class StrategyVariantEcewff : OpenStringEnum<StrategyVariantEcewff>
{
    private StrategyVariantEcewff(string value) : base(value)
    {
    }

    public static readonly StrategyVariantEcewff Rolling = new("Rolling");

    public static readonly StrategyVariantEcewff ReplaceRootVolume = new("ReplaceRootVolume");

    public TResult Match<TResult>(Func<TResult> onRolling,
        Func<TResult> onReplaceRootVolume,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rolling => onRolling(),
            _ when this == ReplaceRootVolume => onReplaceRootVolume(),
            _ => otherwise(Value)
        };

    public void Match(Action onRolling, Action onReplaceRootVolume, Action<string> otherwise)
    {
        if (this == Rolling) onRolling();
        else if (this == ReplaceRootVolume) onReplaceRootVolume();
        else otherwise(Value);
    }
}
