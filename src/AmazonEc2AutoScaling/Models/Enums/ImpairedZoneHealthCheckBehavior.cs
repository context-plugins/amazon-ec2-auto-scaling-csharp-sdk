using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Specifies the health check behavior for the impaired Availability Zone in an active zonal shift. If you select Replace unhealthy, instances that appear unhealthy will be replaced in all Availability Zones. If you select Ignore unhealthy, instances will not be replaced in the Availability Zone with the active zonal shift. For more information, see Auto Scaling group zonal shift in the Amazon EC2 Auto Scaling User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImpairedZoneHealthCheckBehavior>))]
public sealed class ImpairedZoneHealthCheckBehavior : OpenStringEnum<ImpairedZoneHealthCheckBehavior>
{
    private ImpairedZoneHealthCheckBehavior(string value) : base(value)
    {
    }

    public static readonly ImpairedZoneHealthCheckBehavior ReplaceUnhealthy = new("ReplaceUnhealthy");

    public static readonly ImpairedZoneHealthCheckBehavior IgnoreUnhealthy = new("IgnoreUnhealthy");

    public TResult Match<TResult>(Func<TResult> onReplaceUnhealthy,
        Func<TResult> onIgnoreUnhealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReplaceUnhealthy => onReplaceUnhealthy(),
            _ when this == IgnoreUnhealthy => onIgnoreUnhealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplaceUnhealthy, Action onIgnoreUnhealthy, Action<string> otherwise)
    {
        if (this == ReplaceUnhealthy) onReplaceUnhealthy();
        else if (this == IgnoreUnhealthy) onIgnoreUnhealthy();
        else otherwise(Value);
    }
}
