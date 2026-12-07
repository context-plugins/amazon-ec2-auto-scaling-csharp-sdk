using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The deletion protection setting for the Auto Scaling group. This setting helps safeguard your Auto Scaling group and its instances by controlling whether the DeleteAutoScalingGroup operation is allowed. When deletion protection is enabled, users cannot delete the Auto Scaling group according to the specified protection level until the setting is changed back to a less restrictive level. The valid values are none, prevent-force-deletion, and prevent-all-deletion. Default: none For more information, see Configure deletion protection for your Amazon EC2 Auto Scaling resources in the Amazon EC2 Au
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeletionProtectionVariantEehtrr>))]
public sealed class DeletionProtectionVariantEehtrr : OpenStringEnum<DeletionProtectionVariantEehtrr>
{
    private DeletionProtectionVariantEehtrr(string value) : base(value)
    {
    }

    public static readonly DeletionProtectionVariantEehtrr None = new("none");

    public static readonly DeletionProtectionVariantEehtrr PreventForceDeletion = new("prevent-force-deletion");

    public static readonly DeletionProtectionVariantEehtrr PreventAllDeletion = new("prevent-all-deletion");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onPreventForceDeletion,
        Func<TResult> onPreventAllDeletion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == PreventForceDeletion => onPreventForceDeletion(),
            _ when this == PreventAllDeletion => onPreventAllDeletion(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onPreventForceDeletion,
        Action onPreventAllDeletion,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == PreventForceDeletion) onPreventForceDeletion();
        else if (this == PreventAllDeletion) onPreventAllDeletion();
        else otherwise(Value);
    }
}
