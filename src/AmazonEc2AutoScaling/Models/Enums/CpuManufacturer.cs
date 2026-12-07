using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CpuManufacturer>))]
public sealed class CpuManufacturer : OpenStringEnum<CpuManufacturer>
{
    private CpuManufacturer(string value) : base(value)
    {
    }

    public static readonly CpuManufacturer Intel = new("intel");

    public static readonly CpuManufacturer Amd = new("amd");

    public static readonly CpuManufacturer AmazonWebServices = new("amazon-web-services");

    public static readonly CpuManufacturer Apple = new("apple");

    public TResult Match<TResult>(Func<TResult> onIntel,
        Func<TResult> onAmd,
        Func<TResult> onAmazonWebServices,
        Func<TResult> onApple,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Intel => onIntel(),
            _ when this == Amd => onAmd(),
            _ when this == AmazonWebServices => onAmazonWebServices(),
            _ when this == Apple => onApple(),
            _ => otherwise(Value)
        };

    public void Match(Action onIntel,
        Action onAmd,
        Action onAmazonWebServices,
        Action onApple,
        Action<string> otherwise)
    {
        if (this == Intel) onIntel();
        else if (this == Amd) onAmd();
        else if (this == AmazonWebServices) onAmazonWebServices();
        else if (this == Apple) onApple();
        else otherwise(Value);
    }
}
