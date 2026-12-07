using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The deletion protection setting for the Auto Scaling group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeletionProtection>))]
public sealed class DeletionProtection : OpenStringEnum<DeletionProtection>
{
    private DeletionProtection(string value) : base(value)
    {
    }

    public static readonly DeletionProtection None = new("none");

    public static readonly DeletionProtection PreventForceDeletion = new("prevent-force-deletion");

    public static readonly DeletionProtection PreventAllDeletion = new("prevent-all-deletion");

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
