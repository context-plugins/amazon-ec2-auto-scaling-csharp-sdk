using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The scaling status of the resource. Active - The scaling configuration is active. Inactive - The scaling configuration is not active because the scaling plan is being created or the scaling configuration could not be applied. Check the status message for more information. PartiallyActive - The scaling configuration is partially active because the scaling plan is being created or deleted or the scaling configuration could not be fully applied. Check the status message for more information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScalingStatusCode>))]
public sealed class ScalingStatusCode : OpenStringEnum<ScalingStatusCode>
{
    private ScalingStatusCode(string value) : base(value)
    {
    }

    public static readonly ScalingStatusCode Inactive = new("Inactive");

    public static readonly ScalingStatusCode PartiallyActive = new("PartiallyActive");

    public static readonly ScalingStatusCode Active = new("Active");

    public TResult Match<TResult>(Func<TResult> onInactive,
        Func<TResult> onPartiallyActive,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inactive => onInactive(),
            _ when this == PartiallyActive => onPartiallyActive(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onInactive, Action onPartiallyActive, Action onActive, Action<string> otherwise)
    {
        if (this == Inactive) onInactive();
        else if (this == PartiallyActive) onPartiallyActive();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
