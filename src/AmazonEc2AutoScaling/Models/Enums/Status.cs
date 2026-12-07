using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The status of a warm pool that is marked for deletion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status PendingDelete = new("PendingDelete");

    public TResult Match<TResult>(Func<TResult> onPendingDelete, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingDelete => onPendingDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingDelete, Action<string> otherwise)
    {
        if (this == PendingDelete) onPendingDelete();
        else otherwise(Value);
    }
}
