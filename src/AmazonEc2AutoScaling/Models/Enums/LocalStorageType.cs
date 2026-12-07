using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<LocalStorageType>))]
public sealed class LocalStorageType : OpenStringEnum<LocalStorageType>
{
    private LocalStorageType(string value) : base(value)
    {
    }

    public static readonly LocalStorageType Hdd = new("hdd");

    public static readonly LocalStorageType Ssd = new("ssd");

    public TResult Match<TResult>(Func<TResult> onHdd, Func<TResult> onSsd, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hdd => onHdd(),
            _ when this == Ssd => onSsd(),
            _ => otherwise(Value)
        };

    public void Match(Action onHdd, Action onSsd, Action<string> otherwise)
    {
        if (this == Hdd) onHdd();
        else if (this == Ssd) onSsd();
        else otherwise(Value);
    }
}
