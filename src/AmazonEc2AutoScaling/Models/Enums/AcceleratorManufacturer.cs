using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AcceleratorManufacturer>))]
public sealed class AcceleratorManufacturer : OpenStringEnum<AcceleratorManufacturer>
{
    private AcceleratorManufacturer(string value) : base(value)
    {
    }

    public static readonly AcceleratorManufacturer Nvidia = new("nvidia");

    public static readonly AcceleratorManufacturer Amd = new("amd");

    public static readonly AcceleratorManufacturer AmazonWebServices = new("amazon-web-services");

    public static readonly AcceleratorManufacturer Xilinx = new("xilinx");

    public TResult Match<TResult>(Func<TResult> onNvidia,
        Func<TResult> onAmd,
        Func<TResult> onAmazonWebServices,
        Func<TResult> onXilinx,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Nvidia => onNvidia(),
            _ when this == Amd => onAmd(),
            _ when this == AmazonWebServices => onAmazonWebServices(),
            _ when this == Xilinx => onXilinx(),
            _ => otherwise(Value)
        };

    public void Match(Action onNvidia,
        Action onAmd,
        Action onAmazonWebServices,
        Action onXilinx,
        Action<string> otherwise)
    {
        if (this == Nvidia) onNvidia();
        else if (this == Amd) onAmd();
        else if (this == AmazonWebServices) onAmazonWebServices();
        else if (this == Xilinx) onXilinx();
        else otherwise(Value);
    }
}
