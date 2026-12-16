# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonEc2AutoScalingClient](src/AmazonEc2AutoScaling/AmazonEc2AutoScalingClient.cs)

## AutoScalingGroupApi

> Source: [AutoScalingGroupApi](src/AmazonEc2AutoScaling/Api/AutoScalingGroupApi.cs)

<details>
<summary><code>Task CreateAutoScalingGroup(CreateAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

We strongly recommend using a launch template when calling this operation to ensure full functionality for Amazon EC2 Auto Scaling and Amazon EC2. Creates an Auto Scaling group with the specified name and attributes. If you exceed your maximum limit of Auto Scaling groups, the call fails. To query this limit, call the DescribeAccountLimits API. For information about updating this limit, see Quotas for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. If you're new to Amazon EC2 Auto Scaling, see the introductory tutorials in Get started with Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. Every Auto Scaling group has three size properties (DesiredCapacity, MaxSize, and MinSize). Usually, you set these sizes based on a specific number of instances. However, if you configure a mixed instances policy that defines weights for the instance types, you must specify these sizes with the same units that you use for weighting instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutoScalingGroupApi.CreateAutoScalingGroup(new CreateAutoScalingGroupRequest
    {
        Body = new ActionCreateAutoScalingGroupRequest
        {
            AutoScalingGroupName = "some example string",
            MinSize = 1,
            MaxSize = 1,
        },
    });
}
catch (ApiException<CreateAutoScalingGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AutoScalingGroupApi.CreateAutoScalingGroupAsResult(new CreateAutoScalingGroupRequest
{
    Body = new ActionCreateAutoScalingGroupRequest
    {
        AutoScalingGroupName = "some example string",
        MinSize = 1,
        MaxSize = 1,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAutoScalingGroupRequest](src/AmazonEc2AutoScaling/Requests/AutoScalingGroupApi/CreateAutoScalingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[CreateAutoScalingGroupError](src/AmazonEc2AutoScaling/Errors/CreateAutoScalingGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateAutoScalingGroupError&gt;&gt; CreateAutoScalingGroupAsResult(CreateAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAutoScalingGroup(DeleteAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified Auto Scaling group. If the group has instances or scaling activities in progress, you must specify the option to force the deletion in order for it to succeed. The force delete operation will also terminate the EC2 instances. If the group has a warm pool, the force delete option also deletes the warm pool. To remove instances from the Auto Scaling group before deleting it, call the DetachInstances API with the list of instances and the option to decrement the desired capacity. This ensures that Amazon EC2 Auto Scaling does not launch replacement instances. To terminate all instances before deleting the Auto Scaling group, call the UpdateAutoScalingGroup API and set the minimum size and desired capacity of the Auto Scaling group to zero. If the group has scaling policies, deleting the group deletes the policies, the underlying alarm actions, and any alarm that no longer has an associated action. For more information, see Delete your Auto Scaling infrastructure in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutoScalingGroupApi.DeleteAutoScalingGroup(new DeleteAutoScalingGroupRequest
    {
        Body = new ActionDeleteAutoScalingGroupRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<DeleteAutoScalingGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AutoScalingGroupApi.DeleteAutoScalingGroupAsResult(new DeleteAutoScalingGroupRequest
{
    Body = new ActionDeleteAutoScalingGroupRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAutoScalingGroupRequest](src/AmazonEc2AutoScaling/Requests/AutoScalingGroupApi/DeleteAutoScalingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeleteAutoScalingGroupError](src/AmazonEc2AutoScaling/Errors/DeleteAutoScalingGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAutoScalingGroupError&gt;&gt; DeleteAutoScalingGroupAsResult(DeleteAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAutoScalingGroups(DescribeAutoScalingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the Auto Scaling groups in the account and Region. If you specify Auto Scaling group names, the output includes information for only the specified Auto Scaling groups. If you specify filters, the output includes information for only those Auto Scaling groups that meet the filter criteria. If you do not specify group names or filters, the output includes information for all Auto Scaling groups. This operation also returns information about instances in Auto Scaling groups. To retrieve information about the instances in a warm pool, you must call the DescribeWarmPool API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutoScalingGroupApi.DescribeAutoScalingGroups(new DescribeAutoScalingGroupsRequest
    {
        Body = new ActionDescribeAutoScalingGroupsRequest(),
    });
}
catch (ApiException<DescribeAutoScalingGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AutoScalingGroupApi.DescribeAutoScalingGroupsAsResult(new DescribeAutoScalingGroupsRequest
{
    Body = new ActionDescribeAutoScalingGroupsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAutoScalingGroupsRequest](src/AmazonEc2AutoScaling/Requests/AutoScalingGroupApi/DescribeAutoScalingGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeAutoScalingGroupsError](src/AmazonEc2AutoScaling/Errors/DescribeAutoScalingGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAutoScalingGroupsError&gt;&gt; DescribeAutoScalingGroupsAsResult(DescribeAutoScalingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAutoScalingGroup(UpdateAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

We strongly recommend that all Auto Scaling groups use launch templates to ensure full functionality for Amazon EC2 Auto Scaling and Amazon EC2. Updates the configuration for the specified Auto Scaling group. To update an Auto Scaling group, specify the name of the group and the property that you want to change. Any properties that you don't specify are not changed by this update request. The new settings take effect on any scaling activities after this call returns. If you associate a new launch configuration or template with an Auto Scaling group, all new instances will get the updated configuration. Existing instances continue to run with the configuration that they were originally launched with. When you update a group to specify a mixed instances policy instead of a launch configuration or template, existing instances may be replaced to match the new purchasing options that you specified in the policy. For example, if the group currently has 100% On-Demand capacity and the policy specifies 50% Spot capacity, this means that half of your instances will be gradually terminated and relaunched as Spot Instances. When replacing instances, Amazon EC2 Auto Scaling launches new instan

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutoScalingGroupApi.UpdateAutoScalingGroup(new UpdateAutoScalingGroupRequest
    {
        Body = new ActionUpdateAutoScalingGroupRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<UpdateAutoScalingGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AutoScalingGroupApi.UpdateAutoScalingGroupAsResult(new UpdateAutoScalingGroupRequest
{
    Body = new ActionUpdateAutoScalingGroupRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAutoScalingGroupRequest](src/AmazonEc2AutoScaling/Requests/AutoScalingGroupApi/UpdateAutoScalingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[UpdateAutoScalingGroupError](src/AmazonEc2AutoScaling/Errors/UpdateAutoScalingGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateAutoScalingGroupError&gt;&gt; UpdateAutoScalingGroupAsResult(UpdateAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LaunchConfigurationApi

> Source: [LaunchConfigurationApi](src/AmazonEc2AutoScaling/Api/LaunchConfigurationApi.cs)

<details>
<summary><code>Task CreateLaunchConfiguration(CreateLaunchConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a launch configuration. If you exceed your maximum limit of launch configurations, the call fails. To query this limit, call the DescribeAccountLimits API. For information about updating this limit, see Quotas for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. For more information, see Launch configurations in the Amazon EC2 Auto Scaling User Guide. Amazon EC2 Auto Scaling configures instances launched as part of an Auto Scaling group using either a launch template or a launch configuration. We strongly recommend that you do not use launch configurations. They do not provide full functionality for Amazon EC2 Auto Scaling or Amazon EC2. For information about using launch templates, see Launch templates in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LaunchConfigurationApi.CreateLaunchConfiguration(new CreateLaunchConfigurationRequest
    {
        Body = new ActionCreateLaunchConfigurationRequest { LaunchConfigurationName = "some example string" },
    });
}
catch (ApiException<CreateLaunchConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LaunchConfigurationApi.CreateLaunchConfigurationAsResult(new CreateLaunchConfigurationRequest
{
    Body = new ActionCreateLaunchConfigurationRequest { LaunchConfigurationName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLaunchConfigurationRequest](src/AmazonEc2AutoScaling/Requests/LaunchConfigurationApi/CreateLaunchConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[CreateLaunchConfigurationError](src/AmazonEc2AutoScaling/Errors/CreateLaunchConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLaunchConfigurationError&gt;&gt; CreateLaunchConfigurationAsResult(CreateLaunchConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLaunchConfiguration(DeleteLaunchConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified launch configuration. The launch configuration must not be attached to an Auto Scaling group. When this call completes, the launch configuration is no longer available for use.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LaunchConfigurationApi.DeleteLaunchConfiguration(new DeleteLaunchConfigurationRequest
    {
        Body = new ActionDeleteLaunchConfigurationRequest { LaunchConfigurationName = "some example string" },
    });
}
catch (ApiException<DeleteLaunchConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LaunchConfigurationApi.DeleteLaunchConfigurationAsResult(new DeleteLaunchConfigurationRequest
{
    Body = new ActionDeleteLaunchConfigurationRequest { LaunchConfigurationName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLaunchConfigurationRequest](src/AmazonEc2AutoScaling/Requests/LaunchConfigurationApi/DeleteLaunchConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeleteLaunchConfigurationError](src/AmazonEc2AutoScaling/Errors/DeleteLaunchConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLaunchConfigurationError&gt;&gt; DeleteLaunchConfigurationAsResult(DeleteLaunchConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLaunchConfigurations(DescribeLaunchConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the launch configurations in the account and Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LaunchConfigurationApi.DescribeLaunchConfigurations(new DescribeLaunchConfigurationsRequest
    {
        Body = new ActionDescribeLaunchConfigurationsRequest(),
    });
}
catch (ApiException<DescribeLaunchConfigurationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LaunchConfigurationApi.DescribeLaunchConfigurationsAsResult(
    new DescribeLaunchConfigurationsRequest { Body = new ActionDescribeLaunchConfigurationsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLaunchConfigurationsRequest](src/AmazonEc2AutoScaling/Requests/LaunchConfigurationApi/DescribeLaunchConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeLaunchConfigurationsError](src/AmazonEc2AutoScaling/Errors/DescribeLaunchConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLaunchConfigurationsError&gt;&gt; DescribeLaunchConfigurationsAsResult(DescribeLaunchConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LifecycleHookApi

> Source: [LifecycleHookApi](src/AmazonEc2AutoScaling/Api/LifecycleHookApi.cs)

<details>
<summary><code>Task DeleteLifecycleHook(DeleteLifecycleHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified lifecycle hook. If there are any outstanding lifecycle actions, they are completed first (ABANDON for launching instances, CONTINUE for terminating instances).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LifecycleHookApi.DeleteLifecycleHook(new DeleteLifecycleHookRequest
    {
        Body = new ActionDeleteLifecycleHookRequest
        {
            LifecycleHookName = "some example string",
            AutoScalingGroupName = "some example string",
        },
    });
}
catch (ApiException<DeleteLifecycleHookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LifecycleHookApi.DeleteLifecycleHookAsResult(new DeleteLifecycleHookRequest
{
    Body = new ActionDeleteLifecycleHookRequest
    {
        LifecycleHookName = "some example string",
        AutoScalingGroupName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLifecycleHookRequest](src/AmazonEc2AutoScaling/Requests/LifecycleHookApi/DeleteLifecycleHookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeleteLifecycleHookError](src/AmazonEc2AutoScaling/Errors/DeleteLifecycleHookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLifecycleHookError&gt;&gt; DeleteLifecycleHookAsResult(DeleteLifecycleHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLifecycleHooks(DescribeLifecycleHooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the lifecycle hooks for the specified Auto Scaling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LifecycleHookApi.DescribeLifecycleHooks(new DescribeLifecycleHooksRequest
    {
        Body = new ActionDescribeLifecycleHooksRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<DescribeLifecycleHooksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LifecycleHookApi.DescribeLifecycleHooksAsResult(new DescribeLifecycleHooksRequest
{
    Body = new ActionDescribeLifecycleHooksRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLifecycleHooksRequest](src/AmazonEc2AutoScaling/Requests/LifecycleHookApi/DescribeLifecycleHooksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeLifecycleHooksError](src/AmazonEc2AutoScaling/Errors/DescribeLifecycleHooksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLifecycleHooksError&gt;&gt; DescribeLifecycleHooksAsResult(DescribeLifecycleHooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutLifecycleHook(PutLifecycleHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a lifecycle hook for the specified Auto Scaling group. Lifecycle hooks let you create solutions that are aware of events in the Auto Scaling instance lifecycle, and then perform a custom action on instances when the corresponding lifecycle event occurs. This step is a part of the procedure for adding a lifecycle hook to an Auto Scaling group: (Optional) Create a launch template or launch configuration with a user data script that runs while an instance is in a wait state due to a lifecycle hook. (Optional) Create a Lambda function and a rule that allows Amazon EventBridge to invoke your Lambda function when an instance is put into a wait state due to a lifecycle hook. (Optional) Create a notification target and an IAM role. The target can be either an Amazon SQS queue or an Amazon SNS topic. The role allows Amazon EC2 Auto Scaling to publish lifecycle notifications to the target. Create the lifecycle hook. Specify whether the hook is used when the instances launch or terminate. If you need more time, record the lifecycle action heartbeat to keep the instance in a wait state using the RecordLifecycleActionHeartbeat API call. If you finish before the timeout period

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LifecycleHookApi.PutLifecycleHook(new PutLifecycleHookRequest
    {
        Body = new ActionPutLifecycleHookRequest
        {
            LifecycleHookName = "some example string",
            AutoScalingGroupName = "some example string",
        },
    });
}
catch (ApiException<PutLifecycleHookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LifecycleHookApi.PutLifecycleHookAsResult(new PutLifecycleHookRequest
{
    Body = new ActionPutLifecycleHookRequest
    {
        LifecycleHookName = "some example string",
        AutoScalingGroupName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLifecycleHookRequest](src/AmazonEc2AutoScaling/Requests/LifecycleHookApi/PutLifecycleHookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[PutLifecycleHookError](src/AmazonEc2AutoScaling/Errors/PutLifecycleHookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutLifecycleHookError&gt;&gt; PutLifecycleHookAsResult(PutLifecycleHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoadBalancer

> Source: [LoadBalancer](src/AmazonEc2AutoScaling/Api/LoadBalancer.cs)

<details>
<summary><code>Task AttachLoadBalancers(AttachLoadBalancersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API operation is superseded by AttachTrafficSources, which can attach multiple traffic sources types. We recommend using AttachTrafficSources to simplify how you manage traffic sources. However, we continue to support AttachLoadBalancers. You can use both the original AttachLoadBalancers API operation and AttachTrafficSources on the same Auto Scaling group. Attaches one or more Classic Load Balancers to the specified Auto Scaling group. Amazon EC2 Auto Scaling registers the running instances with these Classic Load Balancers. To describe the load balancers for an Auto Scaling group, call the DescribeLoadBalancers API. To detach a load balancer from the Auto Scaling group, call the DetachLoadBalancers API. This operation is additive and does not detach existing Classic Load Balancers or target groups from the Auto Scaling group. For more information, see Use Elastic Load Balancing to distribute traffic across the instances in your Auto Scaling group in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoadBalancer.AttachLoadBalancers(new AttachLoadBalancersRequest
    {
        Body = new ActionAttachLoadBalancersRequest
        {
            AutoScalingGroupName = "some example string",
            LoadBalancerNames = ["some example string"],
        },
    });
}
catch (ApiException<AttachLoadBalancersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoadBalancer.AttachLoadBalancersAsResult(new AttachLoadBalancersRequest
{
    Body = new ActionAttachLoadBalancersRequest
    {
        AutoScalingGroupName = "some example string",
        LoadBalancerNames = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachLoadBalancersRequest](src/AmazonEc2AutoScaling/Requests/LoadBalancer/AttachLoadBalancersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[AttachLoadBalancersError](src/AmazonEc2AutoScaling/Errors/AttachLoadBalancersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachLoadBalancersError&gt;&gt; AttachLoadBalancersAsResult(AttachLoadBalancersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLoadBalancers(DescribeLoadBalancersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API operation is superseded by DescribeTrafficSources, which can describe multiple traffic sources types. We recommend using DescribeTrafficSources to simplify how you manage traffic sources. However, we continue to support DescribeLoadBalancers. You can use both the original DescribeLoadBalancers API operation and DescribeTrafficSources on the same Auto Scaling group. Gets information about the load balancers for the specified Auto Scaling group. This operation describes only Classic Load Balancers. If you have Application Load Balancers, Network Load Balancers, or Gateway Load Balancers, use the DescribeLoadBalancerTargetGroups API instead. To determine the attachment status of the load balancer, use the State element in the response. When you attach a load balancer to an Auto Scaling group, the initial State value is Adding. The state transitions to Added after all Auto Scaling instances are registered with the load balancer. If Elastic Load Balancing health checks are enabled for the Auto Scaling group, the state transitions to InService after at least one Auto Scaling instance passes the health check. When the load balancer is in the InService state, Amazon EC2 Auto Scali

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoadBalancer.DescribeLoadBalancers(new DescribeLoadBalancersOperationRequest
    {
        Body = new ActionDescribeLoadBalancersRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<DescribeLoadBalancersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoadBalancer.DescribeLoadBalancersAsResult(new DescribeLoadBalancersOperationRequest
{
    Body = new ActionDescribeLoadBalancersRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLoadBalancersOperationRequest](src/AmazonEc2AutoScaling/Requests/LoadBalancer/DescribeLoadBalancersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeLoadBalancersError](src/AmazonEc2AutoScaling/Errors/DescribeLoadBalancersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLoadBalancersError&gt;&gt; DescribeLoadBalancersAsResult(DescribeLoadBalancersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachLoadBalancers(DetachLoadBalancersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API operation is superseded by DetachTrafficSources, which can detach multiple traffic sources types. We recommend using DetachTrafficSources to simplify how you manage traffic sources. However, we continue to support DetachLoadBalancers. You can use both the original DetachLoadBalancers API operation and DetachTrafficSources on the same Auto Scaling group. Detaches one or more Classic Load Balancers from the specified Auto Scaling group. This operation detaches only Classic Load Balancers. If you have Application Load Balancers, Network Load Balancers, or Gateway Load Balancers, use the DetachLoadBalancerTargetGroups API instead. When you detach a load balancer, it enters the Removing state while deregistering the instances in the group. When all instances are deregistered, then you can no longer describe the load balancer using the DescribeLoadBalancers API call. The instances remain running.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoadBalancer.DetachLoadBalancers(new DetachLoadBalancersRequest
    {
        Body = new ActionDetachLoadBalancersRequest
        {
            AutoScalingGroupName = "some example string",
            LoadBalancerNames = ["some example string"],
        },
    });
}
catch (ApiException<DetachLoadBalancersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoadBalancer.DetachLoadBalancersAsResult(new DetachLoadBalancersRequest
{
    Body = new ActionDetachLoadBalancersRequest
    {
        AutoScalingGroupName = "some example string",
        LoadBalancerNames = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachLoadBalancersRequest](src/AmazonEc2AutoScaling/Requests/LoadBalancer/DetachLoadBalancersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DetachLoadBalancersError](src/AmazonEc2AutoScaling/Errors/DetachLoadBalancersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachLoadBalancersError&gt;&gt; DetachLoadBalancersAsResult(DetachLoadBalancersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoadBalancerTargetGroup

> Source: [LoadBalancerTargetGroup](src/AmazonEc2AutoScaling/Api/LoadBalancerTargetGroup.cs)

<details>
<summary><code>Task AttachLoadBalancerTargetGroups(AttachLoadBalancerTargetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API operation is superseded by AttachTrafficSources, which can attach multiple traffic sources types. We recommend using AttachTrafficSources to simplify how you manage traffic sources. However, we continue to support AttachLoadBalancerTargetGroups. You can use both the original AttachLoadBalancerTargetGroups API operation and AttachTrafficSources on the same Auto Scaling group. Attaches one or more target groups to the specified Auto Scaling group. This operation is used with the following load balancer types: Application Load Balancer - Operates at the application layer (layer 7) and supports HTTP and HTTPS. Network Load Balancer - Operates at the transport layer (layer 4) and supports TCP, TLS, and UDP. Gateway Load Balancer - Operates at the network layer (layer 3). To describe the target groups for an Auto Scaling group, call the DescribeLoadBalancerTargetGroups API. To detach the target group from the Auto Scaling group, call the DetachLoadBalancerTargetGroups API. This operation is additive and does not detach existing target groups or Classic Load Balancers from the Auto Scaling group. For more information, see Use Elastic Load Balancing to distribute traffic across th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoadBalancerTargetGroup.AttachLoadBalancerTargetGroups(new AttachLoadBalancerTargetGroupsRequest
    {
        Body = new ActionAttachLoadBalancerTargetGroupsRequest
        {
            AutoScalingGroupName = "some example string",
            TargetGroupArNs = ["some example string"],
        },
    });
}
catch (ApiException<AttachLoadBalancerTargetGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoadBalancerTargetGroup.AttachLoadBalancerTargetGroupsAsResult(
    new AttachLoadBalancerTargetGroupsRequest
    {
        Body = new ActionAttachLoadBalancerTargetGroupsRequest
        {
            AutoScalingGroupName = "some example string",
            TargetGroupArNs = ["some example string"],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachLoadBalancerTargetGroupsRequest](src/AmazonEc2AutoScaling/Requests/LoadBalancerTargetGroup/AttachLoadBalancerTargetGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[AttachLoadBalancerTargetGroupsError](src/AmazonEc2AutoScaling/Errors/AttachLoadBalancerTargetGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachLoadBalancerTargetGroupsError&gt;&gt; AttachLoadBalancerTargetGroupsAsResult(AttachLoadBalancerTargetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLoadBalancerTargetGroups(DescribeLoadBalancerTargetGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API operation is superseded by DescribeTrafficSources, which can describe multiple traffic sources types. We recommend using DetachTrafficSources to simplify how you manage traffic sources. However, we continue to support DescribeLoadBalancerTargetGroups. You can use both the original DescribeLoadBalancerTargetGroups API operation and DescribeTrafficSources on the same Auto Scaling group. Gets information about the Elastic Load Balancing target groups for the specified Auto Scaling group. To determine the attachment status of the target group, use the State element in the response. When you attach a target group to an Auto Scaling group, the initial State value is Adding. The state transitions to Added after all Auto Scaling instances are registered with the target group. If Elastic Load Balancing health checks are enabled for the Auto Scaling group, the state transitions to InService after at least one Auto Scaling instance passes the health check. When the target group is in the InService state, Amazon EC2 Auto Scaling can terminate and replace any instances that are reported as unhealthy. If no registered instances pass the health checks, the target group doesn't enter the

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoadBalancerTargetGroup.DescribeLoadBalancerTargetGroups(
        new DescribeLoadBalancerTargetGroupsOperationRequest
        {
            Body = new ActionDescribeLoadBalancerTargetGroupsRequest { AutoScalingGroupName = "some example string" },
        });
}
catch (ApiException<DescribeLoadBalancerTargetGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoadBalancerTargetGroup.DescribeLoadBalancerTargetGroupsAsResult(
    new DescribeLoadBalancerTargetGroupsOperationRequest
    {
        Body = new ActionDescribeLoadBalancerTargetGroupsRequest { AutoScalingGroupName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLoadBalancerTargetGroupsOperationRequest](src/AmazonEc2AutoScaling/Requests/LoadBalancerTargetGroup/DescribeLoadBalancerTargetGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeLoadBalancerTargetGroupsError](src/AmazonEc2AutoScaling/Errors/DescribeLoadBalancerTargetGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLoadBalancerTargetGroupsError&gt;&gt; DescribeLoadBalancerTargetGroupsAsResult(DescribeLoadBalancerTargetGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachLoadBalancerTargetGroups(DetachLoadBalancerTargetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API operation is superseded by DetachTrafficSources, which can detach multiple traffic sources types. We recommend using DetachTrafficSources to simplify how you manage traffic sources. However, we continue to support DetachLoadBalancerTargetGroups. You can use both the original DetachLoadBalancerTargetGroups API operation and DetachTrafficSources on the same Auto Scaling group. Detaches one or more target groups from the specified Auto Scaling group. When you detach a target group, it enters the Removing state while deregistering the instances in the group. When all instances are deregistered, then you can no longer describe the target group using the DescribeLoadBalancerTargetGroups API call. The instances remain running. You can use this operation to detach target groups that were attached by using AttachLoadBalancerTargetGroups, but not for target groups that were attached by using AttachTrafficSources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoadBalancerTargetGroup.DetachLoadBalancerTargetGroups(new DetachLoadBalancerTargetGroupsRequest
    {
        Body = new ActionDetachLoadBalancerTargetGroupsRequest
        {
            AutoScalingGroupName = "some example string",
            TargetGroupArNs = ["some example string"],
        },
    });
}
catch (ApiException<DetachLoadBalancerTargetGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoadBalancerTargetGroup.DetachLoadBalancerTargetGroupsAsResult(
    new DetachLoadBalancerTargetGroupsRequest
    {
        Body = new ActionDetachLoadBalancerTargetGroupsRequest
        {
            AutoScalingGroupName = "some example string",
            TargetGroupArNs = ["some example string"],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachLoadBalancerTargetGroupsRequest](src/AmazonEc2AutoScaling/Requests/LoadBalancerTargetGroup/DetachLoadBalancerTargetGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DetachLoadBalancerTargetGroupsError](src/AmazonEc2AutoScaling/Errors/DetachLoadBalancerTargetGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachLoadBalancerTargetGroupsError&gt;&gt; DetachLoadBalancerTargetGroupsAsResult(DetachLoadBalancerTargetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NotificationConfigurationApi

> Source: [NotificationConfigurationApi](src/AmazonEc2AutoScaling/Api/NotificationConfigurationApi.cs)

<details>
<summary><code>Task DeleteNotificationConfiguration(DeleteNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified notification.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotificationConfigurationApi.DeleteNotificationConfiguration(new DeleteNotificationConfigurationRequest
    {
        Body = new ActionDeleteNotificationConfigurationRequest
        {
            AutoScalingGroupName = "some example string",
            TopicArn = "some example string",
        },
    });
}
catch (ApiException<DeleteNotificationConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotificationConfigurationApi.DeleteNotificationConfigurationAsResult(
    new DeleteNotificationConfigurationRequest
    {
        Body = new ActionDeleteNotificationConfigurationRequest
        {
            AutoScalingGroupName = "some example string",
            TopicArn = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNotificationConfigurationRequest](src/AmazonEc2AutoScaling/Requests/NotificationConfigurationApi/DeleteNotificationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeleteNotificationConfigurationError](src/AmazonEc2AutoScaling/Errors/DeleteNotificationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteNotificationConfigurationError&gt;&gt; DeleteNotificationConfigurationAsResult(DeleteNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeNotificationConfigurations(DescribeNotificationConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the Amazon SNS notifications that are configured for one or more Auto Scaling groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotificationConfigurationApi.DescribeNotificationConfigurations(
        new DescribeNotificationConfigurationsRequest { Body = new ActionDescribeNotificationConfigurationsRequest() });
}
catch (ApiException<DescribeNotificationConfigurationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotificationConfigurationApi.DescribeNotificationConfigurationsAsResult(
    new DescribeNotificationConfigurationsRequest { Body = new ActionDescribeNotificationConfigurationsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeNotificationConfigurationsRequest](src/AmazonEc2AutoScaling/Requests/NotificationConfigurationApi/DescribeNotificationConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeNotificationConfigurationsError](src/AmazonEc2AutoScaling/Errors/DescribeNotificationConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeNotificationConfigurationsError&gt;&gt; DescribeNotificationConfigurationsAsResult(DescribeNotificationConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutNotificationConfiguration(PutNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures an Auto Scaling group to send notifications when specified events take place. Subscribers to the specified topic can have messages delivered to an endpoint such as a web server or an email address. This configuration overwrites any existing configuration. For more information, see Amazon SNS notification options for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. If you exceed your maximum limit of SNS topics, which is 10 per Auto Scaling group, the call fails.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotificationConfigurationApi.PutNotificationConfiguration(new PutNotificationConfigurationRequest
    {
        Body = new ActionPutNotificationConfigurationRequest
        {
            AutoScalingGroupName = "some example string",
            TopicArn = "some example string",
            NotificationTypes = ["some example string"],
        },
    });
}
catch (ApiException<PutNotificationConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotificationConfigurationApi.PutNotificationConfigurationAsResult(
    new PutNotificationConfigurationRequest
    {
        Body = new ActionPutNotificationConfigurationRequest
        {
            AutoScalingGroupName = "some example string",
            TopicArn = "some example string",
            NotificationTypes = ["some example string"],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutNotificationConfigurationRequest](src/AmazonEc2AutoScaling/Requests/NotificationConfigurationApi/PutNotificationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[PutNotificationConfigurationError](src/AmazonEc2AutoScaling/Errors/PutNotificationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutNotificationConfigurationError&gt;&gt; PutNotificationConfigurationAsResult(PutNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonEc2AutoScaling/Api/Operations.cs)

<details>
<summary><code>Task AttachInstances(AttachInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches one or more EC2 instances to the specified Auto Scaling group. When you attach instances, Amazon EC2 Auto Scaling increases the desired capacity of the group by the number of instances being attached. If the number of instances being attached plus the desired capacity of the group exceeds the maximum size of the group, the operation fails. If there is a Classic Load Balancer attached to your Auto Scaling group, the instances are also registered with the load balancer. If there are target groups attached to your Auto Scaling group, the instances are also registered with the target groups. For more information, see Detach or attach instances in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AttachInstances(new AttachInstancesRequest
    {
        Body = new ActionAttachInstancesRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<AttachInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AttachInstancesAsResult(new AttachInstancesRequest
{
    Body = new ActionAttachInstancesRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachInstancesRequest](src/AmazonEc2AutoScaling/Requests/Operations/AttachInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[AttachInstancesError](src/AmazonEc2AutoScaling/Errors/AttachInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachInstancesError&gt;&gt; AttachInstancesAsResult(AttachInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchPutScheduledUpdateGroupAction(BatchPutScheduledUpdateGroupActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates one or more scheduled scaling actions for an Auto Scaling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.BatchPutScheduledUpdateGroupAction(new BatchPutScheduledUpdateGroupActionRequest
    {
        Body = new ActionBatchPutScheduledUpdateGroupActionRequest
        {
            AutoScalingGroupName = "some example string",
            ScheduledUpdateGroupActions = [
                new ScheduledUpdateGroupActionRequest { ScheduledActionName = "some example string" },
            ],
        },
    });
}
catch (ApiException<BatchPutScheduledUpdateGroupActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchPutScheduledUpdateGroupActionAsResult(
    new BatchPutScheduledUpdateGroupActionRequest
    {
        Body = new ActionBatchPutScheduledUpdateGroupActionRequest
        {
            AutoScalingGroupName = "some example string",
            ScheduledUpdateGroupActions = [
                new ScheduledUpdateGroupActionRequest { ScheduledActionName = "some example string" },
            ],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchPutScheduledUpdateGroupActionRequest](src/AmazonEc2AutoScaling/Requests/Operations/BatchPutScheduledUpdateGroupActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[BatchPutScheduledUpdateGroupActionError](src/AmazonEc2AutoScaling/Errors/BatchPutScheduledUpdateGroupActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchPutScheduledUpdateGroupActionError&gt;&gt; BatchPutScheduledUpdateGroupActionAsResult(BatchPutScheduledUpdateGroupActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CancelInstanceRefresh(CancelInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an instance refresh or rollback that is in progress. If an instance refresh or rollback is not in progress, an ActiveInstanceRefreshNotFound error occurs. This operation is part of the instance refresh feature in Amazon EC2 Auto Scaling, which helps you update instances in your Auto Scaling group after you make configuration changes. When you cancel an instance refresh, this does not roll back any changes that it made. Use the RollbackInstanceRefresh API to roll back instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CancelInstanceRefresh(new CancelInstanceRefreshRequest
    {
        Body = new ActionCancelInstanceRefreshRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<CancelInstanceRefreshError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CancelInstanceRefreshAsResult(new CancelInstanceRefreshRequest
{
    Body = new ActionCancelInstanceRefreshRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelInstanceRefreshRequest](src/AmazonEc2AutoScaling/Requests/Operations/CancelInstanceRefreshRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[CancelInstanceRefreshError](src/AmazonEc2AutoScaling/Errors/CancelInstanceRefreshError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelInstanceRefreshError&gt;&gt; CancelInstanceRefreshAsResult(CancelInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CompleteLifecycleAction(CompleteLifecycleActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Completes the lifecycle action for the specified token or instance with the specified result. This step is a part of the procedure for adding a lifecycle hook to an Auto Scaling group: (Optional) Create a launch template or launch configuration with a user data script that runs while an instance is in a wait state due to a lifecycle hook. (Optional) Create a Lambda function and a rule that allows Amazon EventBridge to invoke your Lambda function when an instance is put into a wait state due to a lifecycle hook. (Optional) Create a notification target and an IAM role. The target can be either an Amazon SQS queue or an Amazon SNS topic. The role allows Amazon EC2 Auto Scaling to publish lifecycle notifications to the target. Create the lifecycle hook. Specify whether the hook is used when the instances launch or terminate. If you need more time, record the lifecycle action heartbeat to keep the instance in a wait state. If you finish before the timeout period ends, send a callback by using the CompleteLifecycleAction API call. For more information, see Complete a lifecycle action in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CompleteLifecycleAction(new CompleteLifecycleActionRequest
    {
        Body = new ActionCompleteLifecycleActionRequest
        {
            LifecycleHookName = "some example string",
            AutoScalingGroupName = "some example string",
            LifecycleActionResult = "some example string",
        },
    });
}
catch (ApiException<CompleteLifecycleActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CompleteLifecycleActionAsResult(new CompleteLifecycleActionRequest
{
    Body = new ActionCompleteLifecycleActionRequest
    {
        LifecycleHookName = "some example string",
        AutoScalingGroupName = "some example string",
        LifecycleActionResult = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompleteLifecycleActionRequest](src/AmazonEc2AutoScaling/Requests/Operations/CompleteLifecycleActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[CompleteLifecycleActionError](src/AmazonEc2AutoScaling/Errors/CompleteLifecycleActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CompleteLifecycleActionError&gt;&gt; CompleteLifecycleActionAsResult(CompleteLifecycleActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateOrUpdateTags(CreateOrUpdateTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates tags for the specified Auto Scaling group. When you specify a tag with a key that already exists, the operation overwrites the previous tag definition, and you do not get an error message. For more information, see Tag Auto Scaling groups and instances in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateOrUpdateTags(new CreateOrUpdateTagsRequest
    {
        Body = new ActionCreateOrUpdateTagsRequest { Tags = [new Tag { Key = "some example string" }] },
    });
}
catch (ApiException<CreateOrUpdateTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateOrUpdateTagsAsResult(new CreateOrUpdateTagsRequest
{
    Body = new ActionCreateOrUpdateTagsRequest { Tags = [new Tag { Key = "some example string" }] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOrUpdateTagsRequest](src/AmazonEc2AutoScaling/Requests/Operations/CreateOrUpdateTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[CreateOrUpdateTagsError](src/AmazonEc2AutoScaling/Errors/CreateOrUpdateTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateOrUpdateTagsError&gt;&gt; CreateOrUpdateTagsAsResult(CreateOrUpdateTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTags(DeleteTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified tags.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteTags(new DeleteTagsRequest
    {
        Body = new ActionDeleteTagsRequest { Tags = [new Tag { Key = "some example string" }] },
    });
}
catch (ApiException<DeleteTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteTagsAsResult(new DeleteTagsRequest
{
    Body = new ActionDeleteTagsRequest { Tags = [new Tag { Key = "some example string" }] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTagsRequest](src/AmazonEc2AutoScaling/Requests/Operations/DeleteTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeleteTagsError](src/AmazonEc2AutoScaling/Errors/DeleteTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteTagsError&gt;&gt; DeleteTagsAsResult(DeleteTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccountLimits(DescribeAccountLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the current Amazon EC2 Auto Scaling resource quotas for your account. When you establish an Amazon Web Services account, the account has initial quotas on the maximum number of Auto Scaling groups and launch configurations that you can create in a given Region. For more information, see Quotas for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeAccountLimits(new DescribeAccountLimitsRequest
    {
        Body = new ActionDescribeAccountLimitsRequest(),
    });
}
catch (ApiException<DescribeAccountLimitsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeAccountLimitsAsResult(new DescribeAccountLimitsRequest
{
    Body = new ActionDescribeAccountLimitsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccountLimitsRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeAccountLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeAccountLimitsError](src/AmazonEc2AutoScaling/Errors/DescribeAccountLimitsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAccountLimitsError&gt;&gt; DescribeAccountLimitsAsResult(DescribeAccountLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccountSettings(DescribeAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the current Amazon EC2 Auto Scaling account settings for your account. Account settings are a framework that allows you to enable or disable features for your account. The framework also gives you visibility into features that will be enforced by a given date, providing a time window to prepare for backwards-incompatible changes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeAccountSettings(new DescribeAccountSettingsRequest
    {
        Body = new ActionDescribeAccountSettingsRequest(),
    });
}
catch (ApiException<DescribeAccountSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeAccountSettingsAsResult(new DescribeAccountSettingsRequest
{
    Body = new ActionDescribeAccountSettingsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccountSettingsRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeAccountSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeAccountSettingsError](src/AmazonEc2AutoScaling/Errors/DescribeAccountSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAccountSettingsError&gt;&gt; DescribeAccountSettingsAsResult(DescribeAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAdjustmentTypes(DescribeAdjustmentTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the available adjustment types for step scaling and simple scaling policies. The following adjustment types are supported: ChangeInCapacity ExactCapacity PercentChangeInCapacity

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeAdjustmentTypes(new DescribeAdjustmentTypesRequest
    {
        Body = new ActionDescribeAdjustmentTypesRequest(),
    });
}
catch (ApiException<DescribeAdjustmentTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeAdjustmentTypesAsResult(new DescribeAdjustmentTypesRequest
{
    Body = new ActionDescribeAdjustmentTypesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAdjustmentTypesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeAdjustmentTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeAdjustmentTypesError](src/AmazonEc2AutoScaling/Errors/DescribeAdjustmentTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAdjustmentTypesError&gt;&gt; DescribeAdjustmentTypesAsResult(DescribeAdjustmentTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAutoScalingInstances(DescribeAutoScalingInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the Auto Scaling instances in the account and Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeAutoScalingInstances(new DescribeAutoScalingInstancesRequest
    {
        Body = new ActionDescribeAutoScalingInstancesRequest(),
    });
}
catch (ApiException<DescribeAutoScalingInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeAutoScalingInstancesAsResult(new DescribeAutoScalingInstancesRequest
{
    Body = new ActionDescribeAutoScalingInstancesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAutoScalingInstancesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeAutoScalingInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeAutoScalingInstancesError](src/AmazonEc2AutoScaling/Errors/DescribeAutoScalingInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAutoScalingInstancesError&gt;&gt; DescribeAutoScalingInstancesAsResult(DescribeAutoScalingInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAutoScalingNotificationTypes(DescribeAutoScalingNotificationTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the notification types that are supported by Amazon EC2 Auto Scaling.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeAutoScalingNotificationTypes(new DescribeAutoScalingNotificationTypesRequest
    {
        Body = new ActionDescribeAutoScalingNotificationTypesRequest(),
    });
}
catch (ApiException<DescribeAutoScalingNotificationTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeAutoScalingNotificationTypesAsResult(
    new DescribeAutoScalingNotificationTypesRequest { Body = new ActionDescribeAutoScalingNotificationTypesRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAutoScalingNotificationTypesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeAutoScalingNotificationTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeAutoScalingNotificationTypesError](src/AmazonEc2AutoScaling/Errors/DescribeAutoScalingNotificationTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAutoScalingNotificationTypesError&gt;&gt; DescribeAutoScalingNotificationTypesAsResult(DescribeAutoScalingNotificationTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeInstanceRefreshes(DescribeInstanceRefreshesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the instance refreshes for the specified Auto Scaling group from the previous six weeks. This operation is part of the instance refresh feature in Amazon EC2 Auto Scaling, which helps you update instances in your Auto Scaling group after you make configuration changes. To help you determine the status of an instance refresh, Amazon EC2 Auto Scaling returns information about the instance refreshes you previously initiated, including their status, start time, end time, the percentage of the instance refresh that is complete, and the number of instances remaining to update before the instance refresh is complete. If a rollback is initiated while an instance refresh is in progress, Amazon EC2 Auto Scaling also returns information about the rollback of the instance refresh.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeInstanceRefreshes(new DescribeInstanceRefreshesRequest
    {
        Body = new ActionDescribeInstanceRefreshesRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<DescribeInstanceRefreshesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeInstanceRefreshesAsResult(new DescribeInstanceRefreshesRequest
{
    Body = new ActionDescribeInstanceRefreshesRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInstanceRefreshesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeInstanceRefreshesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeInstanceRefreshesError](src/AmazonEc2AutoScaling/Errors/DescribeInstanceRefreshesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeInstanceRefreshesError&gt;&gt; DescribeInstanceRefreshesAsResult(DescribeInstanceRefreshesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLifecycleHookTypes(DescribeLifecycleHookTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the available types of lifecycle hooks. The following hook types are supported: autoscaling:EC2_INSTANCE_LAUNCHING autoscaling:EC2_INSTANCE_TERMINATING

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeLifecycleHookTypes(new DescribeLifecycleHookTypesRequest
    {
        Body = new ActionDescribeLifecycleHookTypesRequest(),
    });
}
catch (ApiException<DescribeLifecycleHookTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeLifecycleHookTypesAsResult(new DescribeLifecycleHookTypesRequest
{
    Body = new ActionDescribeLifecycleHookTypesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLifecycleHookTypesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeLifecycleHookTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeLifecycleHookTypesError](src/AmazonEc2AutoScaling/Errors/DescribeLifecycleHookTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLifecycleHookTypesError&gt;&gt; DescribeLifecycleHookTypesAsResult(DescribeLifecycleHookTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetricCollectionTypes(DescribeMetricCollectionTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the available CloudWatch metrics for Amazon EC2 Auto Scaling.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeMetricCollectionTypes(new DescribeMetricCollectionTypesRequest
    {
        Body = new ActionDescribeMetricCollectionTypesRequest(),
    });
}
catch (ApiException<DescribeMetricCollectionTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeMetricCollectionTypesAsResult(new DescribeMetricCollectionTypesRequest
{
    Body = new ActionDescribeMetricCollectionTypesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetricCollectionTypesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeMetricCollectionTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeMetricCollectionTypesError](src/AmazonEc2AutoScaling/Errors/DescribeMetricCollectionTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetricCollectionTypesError&gt;&gt; DescribeMetricCollectionTypesAsResult(DescribeMetricCollectionTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeScalingActivities(DescribeScalingActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the scaling activities in the account and Region. When scaling events occur, you see a record of the scaling activity in the scaling activities. For more information, see Verify a scaling activity for an Auto Scaling group in the Amazon EC2 Auto Scaling User Guide. If the scaling event succeeds, the value of the StatusCode element in the response is Successful. If an attempt to launch instances failed, the StatusCode value is Failed or Cancelled and the StatusMessage element in the response indicates the cause of the failure. For help interpreting the StatusMessage, see Troubleshooting Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeScalingActivities(new DescribeScalingActivitiesRequest
    {
        Body = new ActionDescribeScalingActivitiesRequest(),
    });
}
catch (ApiException<DescribeScalingActivitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeScalingActivitiesAsResult(new DescribeScalingActivitiesRequest
{
    Body = new ActionDescribeScalingActivitiesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScalingActivitiesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeScalingActivitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeScalingActivitiesError](src/AmazonEc2AutoScaling/Errors/DescribeScalingActivitiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeScalingActivitiesError&gt;&gt; DescribeScalingActivitiesAsResult(DescribeScalingActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeScalingPlanResources(DescribeScalingPlanResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the scalable resources in the specified scaling plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeScalingPlanResources(new DescribeScalingPlanResourcesOperationRequest
    {
        XAmzTarget = XAmzTarget.AnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources,
    });
}
catch (ApiException<DescribeScalingPlanResourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeScalingPlanResourcesAsResult(
    new DescribeScalingPlanResourcesOperationRequest
    {
        XAmzTarget = XAmzTarget.AnyScaleScalingPlannerFrontendServiceDescribeScalingPlanResources,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScalingPlanResourcesOperationRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeScalingPlanResourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeScalingPlanResourcesError](src/AmazonEc2AutoScaling/Errors/DescribeScalingPlanResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeScalingPlanResourcesError&gt;&gt; DescribeScalingPlanResourcesAsResult(DescribeScalingPlanResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeScalingProcessTypes(DescribeScalingProcessTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the scaling process types for use with the ResumeProcesses and SuspendProcesses APIs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeScalingProcessTypes(new DescribeScalingProcessTypesRequest
    {
        Body = new ActionDescribeScalingProcessTypesRequest(),
    });
}
catch (ApiException<DescribeScalingProcessTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeScalingProcessTypesAsResult(new DescribeScalingProcessTypesRequest
{
    Body = new ActionDescribeScalingProcessTypesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScalingProcessTypesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeScalingProcessTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeScalingProcessTypesError](src/AmazonEc2AutoScaling/Errors/DescribeScalingProcessTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeScalingProcessTypesError&gt;&gt; DescribeScalingProcessTypesAsResult(DescribeScalingProcessTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTags(DescribeTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the specified tags. You can use filters to limit the results. For example, you can query for the tags for a specific Auto Scaling group. You can specify multiple values for a filter. A tag must match at least one of the specified values for it to be included in the results. You can also specify multiple filters. The result includes information for a particular tag only if it matches all the filters. If there's no match, no special message is returned. For more information, see Tag Auto Scaling groups and instances in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeTags(new DescribeTagsRequest { Body = new ActionDescribeTagsRequest() });
}
catch (ApiException<DescribeTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeTagsAsResult(new DescribeTagsRequest
{
    Body = new ActionDescribeTagsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTagsRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeTagsError](src/AmazonEc2AutoScaling/Errors/DescribeTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeTagsError&gt;&gt; DescribeTagsAsResult(DescribeTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTerminationPolicyTypes(DescribeTerminationPolicyTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the termination policies supported by Amazon EC2 Auto Scaling. For more information, see Configure termination policies for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeTerminationPolicyTypes(new DescribeTerminationPolicyTypesRequest
    {
        Body = new ActionDescribeTerminationPolicyTypesRequest(),
    });
}
catch (ApiException<DescribeTerminationPolicyTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeTerminationPolicyTypesAsResult(new DescribeTerminationPolicyTypesRequest
{
    Body = new ActionDescribeTerminationPolicyTypesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTerminationPolicyTypesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DescribeTerminationPolicyTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeTerminationPolicyTypesError](src/AmazonEc2AutoScaling/Errors/DescribeTerminationPolicyTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeTerminationPolicyTypesError&gt;&gt; DescribeTerminationPolicyTypesAsResult(DescribeTerminationPolicyTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachInstances(DetachInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more instances from the specified Auto Scaling group. After the instances are detached, you can manage them independent of the Auto Scaling group. If you do not specify the option to decrement the desired capacity, Amazon EC2 Auto Scaling launches instances to replace the ones that are detached. If there is a Classic Load Balancer attached to the Auto Scaling group, the instances are deregistered from the load balancer. If there are target groups attached to the Auto Scaling group, the instances are deregistered from the target groups. For more information, see Detach or attach instances in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DetachInstances(new DetachInstancesRequest
    {
        Body = new ActionDetachInstancesRequest
        {
            AutoScalingGroupName = "some example string",
            ShouldDecrementDesiredCapacity = true,
        },
    });
}
catch (ApiException<DetachInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DetachInstancesAsResult(new DetachInstancesRequest
{
    Body = new ActionDetachInstancesRequest
    {
        AutoScalingGroupName = "some example string",
        ShouldDecrementDesiredCapacity = true,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachInstancesRequest](src/AmazonEc2AutoScaling/Requests/Operations/DetachInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DetachInstancesError](src/AmazonEc2AutoScaling/Errors/DetachInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachInstancesError&gt;&gt; DetachInstancesAsResult(DetachInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableMetricsCollection(DisableMetricsCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables group metrics collection for the specified Auto Scaling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisableMetricsCollection(new DisableMetricsCollectionRequest
    {
        Body = new ActionDisableMetricsCollectionRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<DisableMetricsCollectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisableMetricsCollectionAsResult(new DisableMetricsCollectionRequest
{
    Body = new ActionDisableMetricsCollectionRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableMetricsCollectionRequest](src/AmazonEc2AutoScaling/Requests/Operations/DisableMetricsCollectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DisableMetricsCollectionError](src/AmazonEc2AutoScaling/Errors/DisableMetricsCollectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableMetricsCollectionError&gt;&gt; DisableMetricsCollectionAsResult(DisableMetricsCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableMetricsCollection(EnableMetricsCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables group metrics collection for the specified Auto Scaling group. You can use these metrics to track changes in an Auto Scaling group and to set alarms on threshold values. You can view group metrics using the Amazon EC2 Auto Scaling console or the CloudWatch console. For more information, see Monitor CloudWatch metrics for your Auto Scaling groups and instances in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EnableMetricsCollection(new EnableMetricsCollectionRequest
    {
        Body = new ActionEnableMetricsCollectionRequest
        {
            AutoScalingGroupName = "some example string",
            Granularity = "some example string",
        },
    });
}
catch (ApiException<EnableMetricsCollectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.EnableMetricsCollectionAsResult(new EnableMetricsCollectionRequest
{
    Body = new ActionEnableMetricsCollectionRequest
    {
        AutoScalingGroupName = "some example string",
        Granularity = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableMetricsCollectionRequest](src/AmazonEc2AutoScaling/Requests/Operations/EnableMetricsCollectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[EnableMetricsCollectionError](src/AmazonEc2AutoScaling/Errors/EnableMetricsCollectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnableMetricsCollectionError&gt;&gt; EnableMetricsCollectionAsResult(EnableMetricsCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnterStandby(EnterStandbyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Moves the specified instances into the standby state. If you choose to decrement the desired capacity of the Auto Scaling group, the instances can enter standby as long as the desired capacity of the Auto Scaling group after the instances are placed into standby is equal to or greater than the minimum capacity of the group. If you choose not to decrement the desired capacity of the Auto Scaling group, the Auto Scaling group launches new instances to replace the instances on standby. For more information, see Temporarily removing instances from your Auto Scaling group in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EnterStandby(new EnterStandbyRequest
    {
        Body = new ActionEnterStandbyRequest
        {
            AutoScalingGroupName = "some example string",
            ShouldDecrementDesiredCapacity = true,
        },
    });
}
catch (ApiException<EnterStandbyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.EnterStandbyAsResult(new EnterStandbyRequest
{
    Body = new ActionEnterStandbyRequest
    {
        AutoScalingGroupName = "some example string",
        ShouldDecrementDesiredCapacity = true,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnterStandbyRequest](src/AmazonEc2AutoScaling/Requests/Operations/EnterStandbyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[EnterStandbyError](src/AmazonEc2AutoScaling/Errors/EnterStandbyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnterStandbyError&gt;&gt; EnterStandbyAsResult(EnterStandbyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExitStandby(ExitStandbyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Moves the specified instances out of the standby state. After you put the instances back in service, the desired capacity is incremented. For more information, see Temporarily removing instances from your Auto Scaling group in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ExitStandby(new ExitStandbyRequest
    {
        Body = new ActionExitStandbyRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<ExitStandbyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ExitStandbyAsResult(new ExitStandbyRequest
{
    Body = new ActionExitStandbyRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExitStandbyRequest](src/AmazonEc2AutoScaling/Requests/Operations/ExitStandbyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[ExitStandbyError](src/AmazonEc2AutoScaling/Errors/ExitStandbyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ExitStandbyError&gt;&gt; ExitStandbyAsResult(ExitStandbyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPredictiveScalingForecast(GetPredictiveScalingForecastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the forecast data for a predictive scaling policy. Load forecasts are predictions of the hourly load values using historical load data from CloudWatch and an analysis of historical trends. Capacity forecasts are represented as predicted values for the minimum capacity that is needed on an hourly basis, based on the hourly load forecast. A minimum of 24 hours of data is required to create the initial forecasts. However, having a full 14 days of historical data results in more accurate forecasts. For more information, see Predictive scaling for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetPredictiveScalingForecast(new GetPredictiveScalingForecastRequest
    {
        Body = new ActionGetPredictiveScalingForecastRequest
        {
            AutoScalingGroupName = "some example string",
            PolicyName = "some example string",
            StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        },
    });
}
catch (ApiException<GetPredictiveScalingForecastError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetPredictiveScalingForecastAsResult(new GetPredictiveScalingForecastRequest
{
    Body = new ActionGetPredictiveScalingForecastRequest
    {
        AutoScalingGroupName = "some example string",
        PolicyName = "some example string",
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPredictiveScalingForecastRequest](src/AmazonEc2AutoScaling/Requests/Operations/GetPredictiveScalingForecastRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[GetPredictiveScalingForecastError](src/AmazonEc2AutoScaling/Errors/GetPredictiveScalingForecastError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPredictiveScalingForecastError&gt;&gt; GetPredictiveScalingForecastAsResult(GetPredictiveScalingForecastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetScalingPlanResourceForecastData(GetScalingPlanResourceForecastDataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the forecast data for a scalable resource. Capacity forecasts are represented as predicted values, or data points, that are calculated using historical data points from a specified CloudWatch load metric. Data points are available for up to 56 days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetScalingPlanResourceForecastData(new GetScalingPlanResourceForecastDataOperationRequest
    {
        XAmzTarget = XAmzTargetGetScalingPlanResourceForecastData.AnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData,
    });
}
catch (ApiException<GetScalingPlanResourceForecastDataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetScalingPlanResourceForecastDataAsResult(
    new GetScalingPlanResourceForecastDataOperationRequest
    {
        XAmzTarget = XAmzTargetGetScalingPlanResourceForecastData.AnyScaleScalingPlannerFrontendServiceGetScalingPlanResourceForecastData,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScalingPlanResourceForecastDataOperationRequest](src/AmazonEc2AutoScaling/Requests/Operations/GetScalingPlanResourceForecastDataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[GetScalingPlanResourceForecastDataError](src/AmazonEc2AutoScaling/Errors/GetScalingPlanResourceForecastDataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetScalingPlanResourceForecastDataError&gt;&gt; GetScalingPlanResourceForecastDataAsResult(GetScalingPlanResourceForecastDataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task LaunchInstances(LaunchInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Launches a specified number of instances in an Auto Scaling group. Returns instance IDs and other details if launch is successful or error details if launch is unsuccessful.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.LaunchInstances(new LaunchInstancesOperationRequest
    {
        Body = new ActionLaunchInstancesRequest
        {
            AutoScalingGroupName = "some example string",
            RequestedCapacity = 1,
            ClientToken = "some example string",
        },
    });
}
catch (ApiException<LaunchInstancesApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.LaunchInstancesAsResult(new LaunchInstancesOperationRequest
{
    Body = new ActionLaunchInstancesRequest
    {
        AutoScalingGroupName = "some example string",
        RequestedCapacity = 1,
        ClientToken = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LaunchInstancesOperationRequest](src/AmazonEc2AutoScaling/Requests/Operations/LaunchInstancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[LaunchInstancesApiError](src/AmazonEc2AutoScaling/Errors/LaunchInstancesApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, LaunchInstancesApiError&gt;&gt; LaunchInstancesAsResult(LaunchInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAccountSetting(PutAccountSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an account setting for your account. You can use this operation to opt in or opt out of features provided through account settings when permitted. Account settings give you control over features that might have backwards-incompatible changes. When Amazon EC2 Auto Scaling introduces such changes, account settings allow you to test and adopt new features. Some account settings are enforced after a specified date. This means that after the enforcement date, you can no longer modify the setting.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutAccountSetting(new PutAccountSettingRequest
    {
        Body = new ActionPutAccountSettingRequest { Name = "some example string", Value = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutAccountSettingAsResult(new PutAccountSettingRequest
{
    Body = new ActionPutAccountSettingRequest { Name = "some example string", Value = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccountSettingRequest](src/AmazonEc2AutoScaling/Requests/Operations/PutAccountSettingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEc2AutoScaling/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; PutAccountSettingAsResult(PutAccountSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutScalingPolicy(PutScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a scaling policy for an Auto Scaling group. Scaling policies are used to scale an Auto Scaling group based on configurable metrics. If no policies are defined, the dynamic scaling and predictive scaling features are not used. For more information about using dynamic scaling, see Target tracking scaling policies and Step and simple scaling policies in the Amazon EC2 Auto Scaling User Guide. For more information about using predictive scaling, see Predictive scaling for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. You can view the scaling policies for an Auto Scaling group using the DescribePolicies API call. If you are no longer using a scaling policy, you can delete it by calling the DeletePolicy API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutScalingPolicy(new PutScalingPolicyRequest
    {
        Body = new ActionPutScalingPolicyRequest
        {
            AutoScalingGroupName = "some example string",
            PolicyName = "some example string",
        },
    });
}
catch (ApiException<PutScalingPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutScalingPolicyAsResult(new PutScalingPolicyRequest
{
    Body = new ActionPutScalingPolicyRequest
    {
        AutoScalingGroupName = "some example string",
        PolicyName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutScalingPolicyRequest](src/AmazonEc2AutoScaling/Requests/Operations/PutScalingPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[PutScalingPolicyError](src/AmazonEc2AutoScaling/Errors/PutScalingPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutScalingPolicyError&gt;&gt; PutScalingPolicyAsResult(PutScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutScheduledUpdateGroupAction(PutScheduledUpdateGroupActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a scheduled scaling action for an Auto Scaling group. For more information, see Scheduled scaling in the Amazon EC2 Auto Scaling User Guide. You can view the scheduled actions for an Auto Scaling group using the DescribeScheduledActions API call. If you are no longer using a scheduled action, you can delete it by calling the DeleteScheduledAction API. If you try to schedule your action in the past, Amazon EC2 Auto Scaling returns an error message.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutScheduledUpdateGroupAction(new PutScheduledUpdateGroupActionRequest
    {
        Body = new ActionPutScheduledUpdateGroupActionRequest
        {
            AutoScalingGroupName = "some example string",
            ScheduledActionName = "some example string",
        },
    });
}
catch (ApiException<PutScheduledUpdateGroupActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutScheduledUpdateGroupActionAsResult(new PutScheduledUpdateGroupActionRequest
{
    Body = new ActionPutScheduledUpdateGroupActionRequest
    {
        AutoScalingGroupName = "some example string",
        ScheduledActionName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutScheduledUpdateGroupActionRequest](src/AmazonEc2AutoScaling/Requests/Operations/PutScheduledUpdateGroupActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[PutScheduledUpdateGroupActionError](src/AmazonEc2AutoScaling/Errors/PutScheduledUpdateGroupActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutScheduledUpdateGroupActionError&gt;&gt; PutScheduledUpdateGroupActionAsResult(PutScheduledUpdateGroupActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RecordLifecycleActionHeartbeat(RecordLifecycleActionHeartbeatRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Records a heartbeat for the lifecycle action associated with the specified token or instance. This extends the timeout by the length of time defined using the PutLifecycleHook API call. This step is a part of the procedure for adding a lifecycle hook to an Auto Scaling group: (Optional) Create a launch template or launch configuration with a user data script that runs while an instance is in a wait state due to a lifecycle hook. (Optional) Create a Lambda function and a rule that allows Amazon EventBridge to invoke your Lambda function when an instance is put into a wait state due to a lifecycle hook. (Optional) Create a notification target and an IAM role. The target can be either an Amazon SQS queue or an Amazon SNS topic. The role allows Amazon EC2 Auto Scaling to publish lifecycle notifications to the target. Create the lifecycle hook. Specify whether the hook is used when the instances launch or terminate. If you need more time, record the lifecycle action heartbeat to keep the instance in a wait state. If you finish before the timeout period ends, send a callback by using the CompleteLifecycleAction API call. For more information, see Amazon EC2 Auto Scaling lifecycle hooks i

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RecordLifecycleActionHeartbeat(new RecordLifecycleActionHeartbeatRequest
    {
        Body = new ActionRecordLifecycleActionHeartbeatRequest
        {
            LifecycleHookName = "some example string",
            AutoScalingGroupName = "some example string",
        },
    });
}
catch (ApiException<RecordLifecycleActionHeartbeatError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RecordLifecycleActionHeartbeatAsResult(new RecordLifecycleActionHeartbeatRequest
{
    Body = new ActionRecordLifecycleActionHeartbeatRequest
    {
        LifecycleHookName = "some example string",
        AutoScalingGroupName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RecordLifecycleActionHeartbeatRequest](src/AmazonEc2AutoScaling/Requests/Operations/RecordLifecycleActionHeartbeatRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[RecordLifecycleActionHeartbeatError](src/AmazonEc2AutoScaling/Errors/RecordLifecycleActionHeartbeatError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RecordLifecycleActionHeartbeatError&gt;&gt; RecordLifecycleActionHeartbeatAsResult(RecordLifecycleActionHeartbeatRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResumeProcesses(ResumeProcessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resumes the specified suspended auto scaling processes, or all suspended process, for the specified Auto Scaling group. For more information, see Suspend and resume Amazon EC2 Auto Scaling processes in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ResumeProcesses(new ResumeProcessesRequest
    {
        Body = new ActionResumeProcessesRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<ResumeProcessesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ResumeProcessesAsResult(new ResumeProcessesRequest
{
    Body = new ActionResumeProcessesRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeProcessesRequest](src/AmazonEc2AutoScaling/Requests/Operations/ResumeProcessesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[ResumeProcessesError](src/AmazonEc2AutoScaling/Errors/ResumeProcessesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ResumeProcessesError&gt;&gt; ResumeProcessesAsResult(ResumeProcessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RollbackInstanceRefresh(RollbackInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an instance refresh that is in progress and rolls back any changes that it made. Amazon EC2 Auto Scaling replaces any instances that were replaced during the instance refresh. This restores your Auto Scaling group to the configuration that it was using before the start of the instance refresh. This operation is part of the instance refresh feature in Amazon EC2 Auto Scaling, which helps you update instances in your Auto Scaling group after you make configuration changes. A rollback is not supported in the following situations: There is no desired configuration specified for the instance refresh. The Auto Scaling group has a launch template that uses an Amazon Web Services Systems Manager parameter instead of an AMI ID for the ImageId property. The Auto Scaling group uses the launch template's $Latest or $Default version. When you receive a successful response from this operation, Amazon EC2 Auto Scaling immediately begins replacing instances. You can check the status of this operation through the DescribeInstanceRefreshes API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RollbackInstanceRefresh(new RollbackInstanceRefreshRequest
    {
        Body = new ActionRollbackInstanceRefreshRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<RollbackInstanceRefreshError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RollbackInstanceRefreshAsResult(new RollbackInstanceRefreshRequest
{
    Body = new ActionRollbackInstanceRefreshRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RollbackInstanceRefreshRequest](src/AmazonEc2AutoScaling/Requests/Operations/RollbackInstanceRefreshRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[RollbackInstanceRefreshError](src/AmazonEc2AutoScaling/Errors/RollbackInstanceRefreshError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RollbackInstanceRefreshError&gt;&gt; RollbackInstanceRefreshAsResult(RollbackInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetDesiredCapacity(SetDesiredCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the size of the specified Auto Scaling group. If a scale-in activity occurs as a result of a new DesiredCapacity value that is lower than the current size of the group, the Auto Scaling group uses its termination policy to determine which instances to terminate. For more information, see Manual scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetDesiredCapacity(new SetDesiredCapacityRequest
    {
        Body = new ActionSetDesiredCapacityRequest
        {
            AutoScalingGroupName = "some example string",
            DesiredCapacity = 1,
        },
    });
}
catch (ApiException<SetDesiredCapacityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetDesiredCapacityAsResult(new SetDesiredCapacityRequest
{
    Body = new ActionSetDesiredCapacityRequest { AutoScalingGroupName = "some example string", DesiredCapacity = 1 },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetDesiredCapacityRequest](src/AmazonEc2AutoScaling/Requests/Operations/SetDesiredCapacityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[SetDesiredCapacityError](src/AmazonEc2AutoScaling/Errors/SetDesiredCapacityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetDesiredCapacityError&gt;&gt; SetDesiredCapacityAsResult(SetDesiredCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetInstanceHealth(SetInstanceHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the health status of the specified instance. For more information, see Set up a custom health check for your Auto Scaling group in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetInstanceHealth(new SetInstanceHealthRequest
    {
        Body = new ActionSetInstanceHealthRequest
        {
            InstanceId = "some example string",
            HealthStatus = "some example string",
        },
    });
}
catch (ApiException<SetInstanceHealthError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetInstanceHealthAsResult(new SetInstanceHealthRequest
{
    Body = new ActionSetInstanceHealthRequest
    {
        InstanceId = "some example string",
        HealthStatus = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetInstanceHealthRequest](src/AmazonEc2AutoScaling/Requests/Operations/SetInstanceHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[SetInstanceHealthError](src/AmazonEc2AutoScaling/Errors/SetInstanceHealthError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetInstanceHealthError&gt;&gt; SetInstanceHealthAsResult(SetInstanceHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetInstanceProtection(SetInstanceProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the instance protection settings of the specified instances. This operation cannot be called on instances in a warm pool. For more information, see Use instance scale-in protection in the Amazon EC2 Auto Scaling User Guide. If you exceed your maximum limit of instance IDs, which is 50 per Auto Scaling group, the call fails.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetInstanceProtection(new SetInstanceProtectionRequest
    {
        Body = new ActionSetInstanceProtectionRequest
        {
            InstanceIds = ["some example string"],
            AutoScalingGroupName = "some example string",
            ProtectedFromScaleIn = true,
        },
    });
}
catch (ApiException<SetInstanceProtectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetInstanceProtectionAsResult(new SetInstanceProtectionRequest
{
    Body = new ActionSetInstanceProtectionRequest
    {
        InstanceIds = ["some example string"],
        AutoScalingGroupName = "some example string",
        ProtectedFromScaleIn = true,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetInstanceProtectionRequest](src/AmazonEc2AutoScaling/Requests/Operations/SetInstanceProtectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[SetInstanceProtectionError](src/AmazonEc2AutoScaling/Errors/SetInstanceProtectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetInstanceProtectionError&gt;&gt; SetInstanceProtectionAsResult(SetInstanceProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartInstanceRefresh(StartInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an instance refresh. This operation is part of the instance refresh feature in Amazon EC2 Auto Scaling, which helps you update instances in your Auto Scaling group. This feature is helpful, for example, when you have a new AMI or a new user data script. You just need to create a new launch template that specifies the new AMI or user data script. Then start an instance refresh to immediately begin the process of updating instances in the group. If successful, the request's response contains a unique ID that you can use to track the progress of the instance refresh. To query its status, call the DescribeInstanceRefreshes API. To describe the instance refreshes that have already run, call the DescribeInstanceRefreshes API. To cancel an instance refresh that is in progress, use the CancelInstanceRefresh API. An instance refresh might fail for several reasons, such as EC2 launch failures, misconfigured health checks, or not ignoring or allowing the termination of instances that are in Standby state or protected from scale in. You can monitor for failed EC2 launches using the scaling activities. To find the scaling activities, call the DescribeScalingActivities API. If you enable

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartInstanceRefresh(new StartInstanceRefreshRequest
    {
        Body = new ActionStartInstanceRefreshRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<StartInstanceRefreshError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartInstanceRefreshAsResult(new StartInstanceRefreshRequest
{
    Body = new ActionStartInstanceRefreshRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartInstanceRefreshRequest](src/AmazonEc2AutoScaling/Requests/Operations/StartInstanceRefreshRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[StartInstanceRefreshError](src/AmazonEc2AutoScaling/Errors/StartInstanceRefreshError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartInstanceRefreshError&gt;&gt; StartInstanceRefreshAsResult(StartInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SuspendProcesses(SuspendProcessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Suspends the specified auto scaling processes, or all processes, for the specified Auto Scaling group. If you suspend either the Launch or Terminate process types, it can prevent other process types from functioning properly. For more information, see Suspend and resume Amazon EC2 Auto Scaling processes in the Amazon EC2 Auto Scaling User Guide. To resume processes that have been suspended, call the ResumeProcesses API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SuspendProcesses(new SuspendProcessesRequest
    {
        Body = new ActionSuspendProcessesRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<SuspendProcessesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SuspendProcessesAsResult(new SuspendProcessesRequest
{
    Body = new ActionSuspendProcessesRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuspendProcessesRequest](src/AmazonEc2AutoScaling/Requests/Operations/SuspendProcessesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[SuspendProcessesError](src/AmazonEc2AutoScaling/Errors/SuspendProcessesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SuspendProcessesError&gt;&gt; SuspendProcessesAsResult(SuspendProcessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TerminateInstanceInAutoScalingGroup(TerminateInstanceInAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Terminates the specified instance and optionally adjusts the desired group size. This operation cannot be called on instances in a warm pool. This call simply makes a termination request. The instances are not terminated immediately. When an instance is terminated, the instance status changes to terminated. You can't connect to or start an instance after you've terminated it. If you do not specify the option to decrement the desired capacity, Amazon EC2 Auto Scaling launches instances to replace the ones that are terminated. To terminate multiple instances in a single call, use the InstanceIds and AutoScalingGroupName parameters instead of InstanceId. When terminating multiple instances, the response populates Activities instead of Activity. By default, Amazon EC2 Auto Scaling balances instances across all Availability Zones. If you decrement the desired capacity, your Auto Scaling group can become unbalanced between Availability Zones. Amazon EC2 Auto Scaling tries to rebalance the group, and rebalancing might terminate instances in other zones. For more information, see Manual scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TerminateInstanceInAutoScalingGroup(new TerminateInstanceInAutoScalingGroupRequest
    {
        Body = new ActionTerminateInstanceInAutoScalingGroupRequest { ShouldDecrementDesiredCapacity = true },
    });
}
catch (ApiException<TerminateInstanceInAutoScalingGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TerminateInstanceInAutoScalingGroupAsResult(
    new TerminateInstanceInAutoScalingGroupRequest
    {
        Body = new ActionTerminateInstanceInAutoScalingGroupRequest { ShouldDecrementDesiredCapacity = true },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateInstanceInAutoScalingGroupRequest](src/AmazonEc2AutoScaling/Requests/Operations/TerminateInstanceInAutoScalingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[TerminateInstanceInAutoScalingGroupError](src/AmazonEc2AutoScaling/Errors/TerminateInstanceInAutoScalingGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TerminateInstanceInAutoScalingGroupError&gt;&gt; TerminateInstanceInAutoScalingGroupAsResult(TerminateInstanceInAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policy

> Source: [Policy](src/AmazonEc2AutoScaling/Api/Policy.cs)

<details>
<summary><code>Task DeletePolicy(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified scaling policy. Deleting either a step scaling policy or a simple scaling policy deletes the underlying alarm action, but does not delete the alarm, even if it no longer has an associated action. For more information, see Delete a scaling policy in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policy.DeletePolicy(new DeletePolicyRequest
    {
        Body = new ActionDeletePolicyRequest { PolicyName = "some example string" },
    });
}
catch (ApiException<DeletePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.DeletePolicyAsResult(new DeletePolicyRequest
{
    Body = new ActionDeletePolicyRequest { PolicyName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyRequest](src/AmazonEc2AutoScaling/Requests/Policy/DeletePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyError](src/AmazonEc2AutoScaling/Errors/DeletePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePolicyError&gt;&gt; DeletePolicyAsResult(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePolicies(DescribePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the scaling policies in the account and Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policy.DescribePolicies(new DescribePoliciesRequest { Body = new ActionDescribePoliciesRequest() });
}
catch (ApiException<DescribePoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.DescribePoliciesAsResult(new DescribePoliciesRequest
{
    Body = new ActionDescribePoliciesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePoliciesRequest](src/AmazonEc2AutoScaling/Requests/Policy/DescribePoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribePoliciesError](src/AmazonEc2AutoScaling/Errors/DescribePoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribePoliciesError&gt;&gt; DescribePoliciesAsResult(DescribePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExecutePolicy(ExecutePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes the specified policy. This can be useful for testing the design of your scaling policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policy.ExecutePolicy(new ExecutePolicyRequest
    {
        Body = new ActionExecutePolicyRequest { PolicyName = "some example string" },
    });
}
catch (ApiException<ExecutePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.ExecutePolicyAsResult(new ExecutePolicyRequest
{
    Body = new ActionExecutePolicyRequest { PolicyName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecutePolicyRequest](src/AmazonEc2AutoScaling/Requests/Policy/ExecutePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[ExecutePolicyError](src/AmazonEc2AutoScaling/Errors/ExecutePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ExecutePolicyError&gt;&gt; ExecutePolicyAsResult(ExecutePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ScalingPlanApi

> Source: [ScalingPlanApi](src/AmazonEc2AutoScaling/Api/ScalingPlanApi.cs)

<details>
<summary><code>Task CreateScalingPlan(CreateScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a scaling plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScalingPlanApi.CreateScalingPlan(new CreateScalingPlanOperationRequest
    {
        XAmzTarget = XAmzTargetAutoScalingScalingPlanApi.AnyScaleScalingPlannerFrontendServiceCreateScalingPlan,
    });
}
catch (ApiException<CreateScalingPlanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScalingPlanApi.CreateScalingPlanAsResult(new CreateScalingPlanOperationRequest
{
    XAmzTarget = XAmzTargetAutoScalingScalingPlanApi.AnyScaleScalingPlannerFrontendServiceCreateScalingPlan,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScalingPlanOperationRequest](src/AmazonEc2AutoScaling/Requests/ScalingPlanApi/CreateScalingPlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[CreateScalingPlanError](src/AmazonEc2AutoScaling/Errors/CreateScalingPlanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateScalingPlanError&gt;&gt; CreateScalingPlanAsResult(CreateScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteScalingPlan(DeleteScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified scaling plan. Deleting a scaling plan deletes the underlying ScalingInstruction for all of the scalable resources that are covered by the plan. If the plan has launched resources or has scaling activities in progress, you must delete those resources separately.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScalingPlanApi.DeleteScalingPlan(new DeleteScalingPlanOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteScalingPlan.AnyScaleScalingPlannerFrontendServiceDeleteScalingPlan,
    });
}
catch (ApiException<DeleteScalingPlanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScalingPlanApi.DeleteScalingPlanAsResult(new DeleteScalingPlanOperationRequest
{
    XAmzTarget = XAmzTargetDeleteScalingPlan.AnyScaleScalingPlannerFrontendServiceDeleteScalingPlan,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScalingPlanOperationRequest](src/AmazonEc2AutoScaling/Requests/ScalingPlanApi/DeleteScalingPlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeleteScalingPlanError](src/AmazonEc2AutoScaling/Errors/DeleteScalingPlanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteScalingPlanError&gt;&gt; DeleteScalingPlanAsResult(DeleteScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeScalingPlans(DescribeScalingPlansOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more of your scaling plans.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScalingPlanApi.DescribeScalingPlans(new DescribeScalingPlansOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeScalingPlans.AnyScaleScalingPlannerFrontendServiceDescribeScalingPlans,
    });
}
catch (ApiException<DescribeScalingPlansError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScalingPlanApi.DescribeScalingPlansAsResult(new DescribeScalingPlansOperationRequest
{
    XAmzTarget = XAmzTargetDescribeScalingPlans.AnyScaleScalingPlannerFrontendServiceDescribeScalingPlans,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScalingPlansOperationRequest](src/AmazonEc2AutoScaling/Requests/ScalingPlanApi/DescribeScalingPlansOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeScalingPlansError](src/AmazonEc2AutoScaling/Errors/DescribeScalingPlansError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeScalingPlansError&gt;&gt; DescribeScalingPlansAsResult(DescribeScalingPlansOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateScalingPlan(UpdateScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified scaling plan. You cannot update a scaling plan if it is in the process of being created, updated, or deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScalingPlanApi.UpdateScalingPlan(new UpdateScalingPlanOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateScalingPlan.AnyScaleScalingPlannerFrontendServiceUpdateScalingPlan,
    });
}
catch (ApiException<UpdateScalingPlanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScalingPlanApi.UpdateScalingPlanAsResult(new UpdateScalingPlanOperationRequest
{
    XAmzTarget = XAmzTargetUpdateScalingPlan.AnyScaleScalingPlannerFrontendServiceUpdateScalingPlan,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScalingPlanOperationRequest](src/AmazonEc2AutoScaling/Requests/ScalingPlanApi/UpdateScalingPlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[UpdateScalingPlanError](src/AmazonEc2AutoScaling/Errors/UpdateScalingPlanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateScalingPlanError&gt;&gt; UpdateScalingPlanAsResult(UpdateScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ScheduledAction

> Source: [ScheduledAction](src/AmazonEc2AutoScaling/Api/ScheduledAction.cs)

<details>
<summary><code>Task BatchDeleteScheduledAction(BatchDeleteScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one or more scheduled actions for the specified Auto Scaling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScheduledAction.BatchDeleteScheduledAction(new BatchDeleteScheduledActionRequest
    {
        Body = new ActionBatchDeleteScheduledActionRequest
        {
            AutoScalingGroupName = "some example string",
            ScheduledActionNames = ["some example string"],
        },
    });
}
catch (ApiException<BatchDeleteScheduledActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduledAction.BatchDeleteScheduledActionAsResult(new BatchDeleteScheduledActionRequest
{
    Body = new ActionBatchDeleteScheduledActionRequest
    {
        AutoScalingGroupName = "some example string",
        ScheduledActionNames = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteScheduledActionRequest](src/AmazonEc2AutoScaling/Requests/ScheduledAction/BatchDeleteScheduledActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteScheduledActionError](src/AmazonEc2AutoScaling/Errors/BatchDeleteScheduledActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchDeleteScheduledActionError&gt;&gt; BatchDeleteScheduledActionAsResult(BatchDeleteScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteScheduledAction(DeleteScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified scheduled action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScheduledAction.DeleteScheduledAction(new DeleteScheduledActionRequest
    {
        Body = new ActionDeleteScheduledActionRequest
        {
            AutoScalingGroupName = "some example string",
            ScheduledActionName = "some example string",
        },
    });
}
catch (ApiException<DeleteScheduledActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduledAction.DeleteScheduledActionAsResult(new DeleteScheduledActionRequest
{
    Body = new ActionDeleteScheduledActionRequest
    {
        AutoScalingGroupName = "some example string",
        ScheduledActionName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScheduledActionRequest](src/AmazonEc2AutoScaling/Requests/ScheduledAction/DeleteScheduledActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeleteScheduledActionError](src/AmazonEc2AutoScaling/Errors/DeleteScheduledActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteScheduledActionError&gt;&gt; DeleteScheduledActionAsResult(DeleteScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeScheduledActions(DescribeScheduledActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the scheduled actions that haven't run or that have not reached their end time. To describe the scaling activities for scheduled actions that have already run, call the DescribeScalingActivities API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScheduledAction.DescribeScheduledActions(new DescribeScheduledActionsRequest
    {
        Body = new ActionDescribeScheduledActionsRequest(),
    });
}
catch (ApiException<DescribeScheduledActionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduledAction.DescribeScheduledActionsAsResult(new DescribeScheduledActionsRequest
{
    Body = new ActionDescribeScheduledActionsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScheduledActionsRequest](src/AmazonEc2AutoScaling/Requests/ScheduledAction/DescribeScheduledActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeScheduledActionsError](src/AmazonEc2AutoScaling/Errors/DescribeScheduledActionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeScheduledActionsError&gt;&gt; DescribeScheduledActionsAsResult(DescribeScheduledActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TrafficSource

> Source: [TrafficSource](src/AmazonEc2AutoScaling/Api/TrafficSource.cs)

<details>
<summary><code>Task AttachTrafficSources(AttachTrafficSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches one or more traffic sources to the specified Auto Scaling group. You can use any of the following as traffic sources for an Auto Scaling group: Application Load Balancer Classic Load Balancer Gateway Load Balancer Network Load Balancer VPC Lattice This operation is additive and does not detach existing traffic sources from the Auto Scaling group. After the operation completes, use the DescribeTrafficSources API to return details about the state of the attachments between traffic sources and your Auto Scaling group. To detach a traffic source from the Auto Scaling group, call the DetachTrafficSources API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrafficSource.AttachTrafficSources(new AttachTrafficSourcesRequest
    {
        Body = new ActionAttachTrafficSourcesRequest
        {
            AutoScalingGroupName = "some example string",
            TrafficSources = [new TrafficSourceIdentifier { Identifier = "some example string" }],
        },
    });
}
catch (ApiException<AttachTrafficSourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TrafficSource.AttachTrafficSourcesAsResult(new AttachTrafficSourcesRequest
{
    Body = new ActionAttachTrafficSourcesRequest
    {
        AutoScalingGroupName = "some example string",
        TrafficSources = [new TrafficSourceIdentifier { Identifier = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachTrafficSourcesRequest](src/AmazonEc2AutoScaling/Requests/TrafficSource/AttachTrafficSourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[AttachTrafficSourcesError](src/AmazonEc2AutoScaling/Errors/AttachTrafficSourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachTrafficSourcesError&gt;&gt; AttachTrafficSourcesAsResult(AttachTrafficSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTrafficSources(DescribeTrafficSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the traffic sources for the specified Auto Scaling group. You can optionally provide a traffic source type. If you provide a traffic source type, then the results only include that traffic source type. If you do not provide a traffic source type, then the results include all the traffic sources for the specified Auto Scaling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrafficSource.DescribeTrafficSources(new DescribeTrafficSourcesOperationRequest
    {
        Body = new ActionDescribeTrafficSourcesRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<DescribeTrafficSourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TrafficSource.DescribeTrafficSourcesAsResult(new DescribeTrafficSourcesOperationRequest
{
    Body = new ActionDescribeTrafficSourcesRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTrafficSourcesOperationRequest](src/AmazonEc2AutoScaling/Requests/TrafficSource/DescribeTrafficSourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeTrafficSourcesError](src/AmazonEc2AutoScaling/Errors/DescribeTrafficSourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeTrafficSourcesError&gt;&gt; DescribeTrafficSourcesAsResult(DescribeTrafficSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachTrafficSources(DetachTrafficSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches one or more traffic sources from the specified Auto Scaling group. When you detach a traffic source, it enters the Removing state while deregistering the instances in the group. When all instances are deregistered, then you can no longer describe the traffic source using the DescribeTrafficSources API call. The instances continue to run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrafficSource.DetachTrafficSources(new DetachTrafficSourcesRequest
    {
        Body = new ActionDetachTrafficSourcesRequest
        {
            AutoScalingGroupName = "some example string",
            TrafficSources = [new TrafficSourceIdentifier { Identifier = "some example string" }],
        },
    });
}
catch (ApiException<DetachTrafficSourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TrafficSource.DetachTrafficSourcesAsResult(new DetachTrafficSourcesRequest
{
    Body = new ActionDetachTrafficSourcesRequest
    {
        AutoScalingGroupName = "some example string",
        TrafficSources = [new TrafficSourceIdentifier { Identifier = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachTrafficSourcesRequest](src/AmazonEc2AutoScaling/Requests/TrafficSource/DetachTrafficSourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DetachTrafficSourcesError](src/AmazonEc2AutoScaling/Errors/DetachTrafficSourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachTrafficSourcesError&gt;&gt; DetachTrafficSourcesAsResult(DetachTrafficSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WarmPool

> Source: [WarmPool](src/AmazonEc2AutoScaling/Api/WarmPool.cs)

<details>
<summary><code>Task DeleteWarmPool(DeleteWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the warm pool for the specified Auto Scaling group. For more information, see Warm pools for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WarmPool.DeleteWarmPool(new DeleteWarmPoolRequest
    {
        Body = new ActionDeleteWarmPoolRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<DeleteWarmPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WarmPool.DeleteWarmPoolAsResult(new DeleteWarmPoolRequest
{
    Body = new ActionDeleteWarmPoolRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWarmPoolRequest](src/AmazonEc2AutoScaling/Requests/WarmPool/DeleteWarmPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DeleteWarmPoolError](src/AmazonEc2AutoScaling/Errors/DeleteWarmPoolError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteWarmPoolError&gt;&gt; DeleteWarmPoolAsResult(DeleteWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeWarmPool(DescribeWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a warm pool and its instances. For more information, see Warm pools for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WarmPool.DescribeWarmPool(new DescribeWarmPoolRequest
    {
        Body = new ActionDescribeWarmPoolRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<DescribeWarmPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WarmPool.DescribeWarmPoolAsResult(new DescribeWarmPoolRequest
{
    Body = new ActionDescribeWarmPoolRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeWarmPoolRequest](src/AmazonEc2AutoScaling/Requests/WarmPool/DescribeWarmPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[DescribeWarmPoolError](src/AmazonEc2AutoScaling/Errors/DescribeWarmPoolError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeWarmPoolError&gt;&gt; DescribeWarmPoolAsResult(DescribeWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutWarmPool(PutWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a warm pool for the specified Auto Scaling group. A warm pool is a pool of pre-initialized EC2 instances that sits alongside the Auto Scaling group. Whenever your application needs to scale out, the Auto Scaling group can draw on the warm pool to meet its new desired capacity. This operation must be called from the Region in which the Auto Scaling group was created. You can view the instances in the warm pool using the DescribeWarmPool API call. If you are no longer using a warm pool, you can delete it by calling the DeleteWarmPool API. For more information, see Warm pools for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WarmPool.PutWarmPool(new PutWarmPoolRequest
    {
        Body = new ActionPutWarmPoolRequest { AutoScalingGroupName = "some example string" },
    });
}
catch (ApiException<PutWarmPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WarmPool.PutWarmPoolAsResult(new PutWarmPoolRequest
{
    Body = new ActionPutWarmPoolRequest { AutoScalingGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutWarmPoolRequest](src/AmazonEc2AutoScaling/Requests/WarmPool/PutWarmPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEc2AutoScaling/Core/Exceptions/ApiException.cs)&lt;[PutWarmPoolError](src/AmazonEc2AutoScaling/Errors/PutWarmPoolError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutWarmPoolError&gt;&gt; PutWarmPoolAsResult(PutWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

