using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The strategy to use for the instance refresh. This determines how instances in the Auto Scaling group are updated. Default is Rolling. Rolling – Terminates instances and launches replacements in batches ReplaceRootVolume – Updates instances by replacing only the root volume without terminating the instance
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Strategy>))]
public sealed class Strategy : OpenStringEnum<Strategy>
{
    private Strategy(string value) : base(value)
    {
    }

    public static readonly Strategy Rolling = new("Rolling");

    public static readonly Strategy ReplaceRootVolume = new("ReplaceRootVolume");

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
