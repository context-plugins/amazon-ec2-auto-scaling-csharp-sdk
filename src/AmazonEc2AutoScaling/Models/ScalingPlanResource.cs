using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record ScalingPlanResource
{
    /// <summary>
    /// The name of the scaling plan.
    /// </summary>
    [JsonPropertyName("ScalingPlanName")]
    public required string ScalingPlanName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version number of the scaling plan.
    /// </summary>
    [JsonPropertyName("ScalingPlanVersion")]
    public required int ScalingPlanVersion { get; init; }

    /// <summary>
    /// The namespace of the AWS service.
    /// </summary>
    [JsonPropertyName("ServiceNamespace")]
    public required ServiceNamespace ServiceNamespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the resource. This string consists of the resource type and unique identifier. Auto Scaling group - The resource type is autoScalingGroup and the unique identifier is the name of the Auto Scaling group. Example: autoScalingGroup/my-asg. ECS service - The resource type is service and the unique identifier is the cluster name and service name. Example: service/default/sample-webapp. Spot Fleet request - The resource type is spot-fleet-request and the unique identifier is the Spot Fleet request ID. Example: spot-fleet-request/sfr-73fbd2ce-aa30-494c-8788-1cee4EXAMPLE. DynamoDB table - Th
    /// </summary>
    [JsonPropertyName("ResourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scalable dimension for the resource. autoscaling:autoScalingGroup:DesiredCapacity - The desired capacity of an Auto Scaling group. ecs:service:DesiredCount - The desired task count of an ECS service. ec2:spot-fleet-request:TargetCapacity - The target capacity of a Spot Fleet request. dynamodb:table:ReadCapacityUnits - The provisioned read capacity for a DynamoDB table. dynamodb:table:WriteCapacityUnits - The provisioned write capacity for a DynamoDB table. dynamodb:index:ReadCapacityUnits - The provisioned read capacity for a DynamoDB global secondary index. dynamodb:index:WriteCapacityUni
    /// </summary>
    [JsonPropertyName("ScalableDimension")]
    public required ScalableDimension ScalableDimension
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scaling policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingPolicies")]
    public IReadOnlyList<AutoscalingPlansScalingPolicy>? ScalingPolicies { get; init; }

    /// <summary>
    /// The scaling status of the resource. Active - The scaling configuration is active. Inactive - The scaling configuration is not active because the scaling plan is being created or the scaling configuration could not be applied. Check the status message for more information. PartiallyActive - The scaling configuration is partially active because the scaling plan is being created or deleted or the scaling configuration could not be fully applied. Check the status message for more information.
    /// </summary>
    [JsonPropertyName("ScalingStatusCode")]
    public required ScalingStatusCode ScalingStatusCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A simple message about the current scaling status of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingStatusMessage")]
    public string? ScalingStatusMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScalingPlanResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScalingPlanName.ValueEquals(other.ScalingPlanName)
            && ScalingPlanVersion.ValueEquals(other.ScalingPlanVersion)
            && ServiceNamespace.ValueEquals(other.ServiceNamespace)
            && ResourceId.ValueEquals(other.ResourceId)
            && ScalableDimension.ValueEquals(other.ScalableDimension)
            && ScalingPolicies.ValueEquals(other.ScalingPolicies)
            && ScalingStatusCode.ValueEquals(other.ScalingStatusCode)
            && ScalingStatusMessage.ValueEquals(other.ScalingStatusMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScalingPlanName);
        hash.AddValue(ScalingPlanVersion);
        hash.AddValue(ServiceNamespace);
        hash.AddValue(ResourceId);
        hash.AddValue(ScalableDimension);
        hash.AddValue(ScalingPolicies);
        hash.AddValue(ScalingStatusCode);
        hash.AddValue(ScalingStatusMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
