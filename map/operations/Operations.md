<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonEc2AutoScaling/Api/Operations.cs` · 39 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachInstances

- **Auth**: `options.Sigv4`
- **Signature**: `AttachInstances(AttachInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachInstancesError>> AttachInstancesAsResult(AttachInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachInstancesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/AttachInstancesRequest.cs` |
| `ActionAttachInstancesRequest` | `src/AmazonEc2AutoScaling/Models/ActionAttachInstancesRequest.cs` |
| `AttachInstancesError` | `src/AmazonEc2AutoScaling/Errors/AttachInstancesError.cs` |

### BatchPutScheduledUpdateGroupAction

- **Auth**: `options.Sigv4`
- **Signature**: `BatchPutScheduledUpdateGroupAction(BatchPutScheduledUpdateGroupActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchPutScheduledUpdateGroupActionError>> BatchPutScheduledUpdateGroupActionAsResult(BatchPutScheduledUpdateGroupActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchPutScheduledUpdateGroupActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchPutScheduledUpdateGroupActionRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/BatchPutScheduledUpdateGroupActionRequest.cs` |
| `ActionBatchPutScheduledUpdateGroupActionRequest` | `src/AmazonEc2AutoScaling/Models/ActionBatchPutScheduledUpdateGroupActionRequest.cs` |
| `BatchPutScheduledUpdateGroupActionError` | `src/AmazonEc2AutoScaling/Errors/BatchPutScheduledUpdateGroupActionError.cs` |

### CancelInstanceRefresh

- **Auth**: `options.Sigv4`
- **Signature**: `CancelInstanceRefresh(CancelInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelInstanceRefreshError>> CancelInstanceRefreshAsResult(CancelInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelInstanceRefreshError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelInstanceRefreshRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/CancelInstanceRefreshRequest.cs` |
| `ActionCancelInstanceRefreshRequest` | `src/AmazonEc2AutoScaling/Models/ActionCancelInstanceRefreshRequest.cs` |
| `CancelInstanceRefreshError` | `src/AmazonEc2AutoScaling/Errors/CancelInstanceRefreshError.cs` |

### CompleteLifecycleAction

- **Auth**: `options.Sigv4`
- **Signature**: `CompleteLifecycleAction(CompleteLifecycleActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CompleteLifecycleActionError>> CompleteLifecycleActionAsResult(CompleteLifecycleActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompleteLifecycleActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteLifecycleActionRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/CompleteLifecycleActionRequest.cs` |
| `ActionCompleteLifecycleActionRequest` | `src/AmazonEc2AutoScaling/Models/ActionCompleteLifecycleActionRequest.cs` |
| `CompleteLifecycleActionError` | `src/AmazonEc2AutoScaling/Errors/CompleteLifecycleActionError.cs` |

### CreateOrUpdateTags

- **Auth**: `options.Sigv4`
- **Signature**: `CreateOrUpdateTags(CreateOrUpdateTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateOrUpdateTagsError>> CreateOrUpdateTagsAsResult(CreateOrUpdateTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOrUpdateTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrUpdateTagsRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/CreateOrUpdateTagsRequest.cs` |
| `ActionCreateOrUpdateTagsRequest` | `src/AmazonEc2AutoScaling/Models/ActionCreateOrUpdateTagsRequest.cs` |
| `CreateOrUpdateTagsError` | `src/AmazonEc2AutoScaling/Errors/CreateOrUpdateTagsError.cs` |

### DeleteTags

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTags(DeleteTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteTagsError>> DeleteTagsAsResult(DeleteTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTagsRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DeleteTagsRequest.cs` |
| `ActionDeleteTagsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDeleteTagsRequest.cs` |
| `DeleteTagsError` | `src/AmazonEc2AutoScaling/Errors/DeleteTagsError.cs` |

### DescribeAccountLimits

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountLimits(DescribeAccountLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAccountLimitsError>> DescribeAccountLimitsAsResult(DescribeAccountLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAccountLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountLimitsRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeAccountLimitsRequest.cs` |
| `ActionDescribeAccountLimitsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeAccountLimitsRequest.cs` |
| `DescribeAccountLimitsError` | `src/AmazonEc2AutoScaling/Errors/DescribeAccountLimitsError.cs` |

### DescribeAccountSettings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountSettings(DescribeAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAccountSettingsError>> DescribeAccountSettingsAsResult(DescribeAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAccountSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountSettingsRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeAccountSettingsRequest.cs` |
| `ActionDescribeAccountSettingsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeAccountSettingsRequest.cs` |
| `DescribeAccountSettingsError` | `src/AmazonEc2AutoScaling/Errors/DescribeAccountSettingsError.cs` |

### DescribeAdjustmentTypes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAdjustmentTypes(DescribeAdjustmentTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAdjustmentTypesError>> DescribeAdjustmentTypesAsResult(DescribeAdjustmentTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAdjustmentTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAdjustmentTypesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeAdjustmentTypesRequest.cs` |
| `ActionDescribeAdjustmentTypesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeAdjustmentTypesRequest.cs` |
| `DescribeAdjustmentTypesError` | `src/AmazonEc2AutoScaling/Errors/DescribeAdjustmentTypesError.cs` |

### DescribeAutoScalingInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAutoScalingInstances(DescribeAutoScalingInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAutoScalingInstancesError>> DescribeAutoScalingInstancesAsResult(DescribeAutoScalingInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAutoScalingInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAutoScalingInstancesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeAutoScalingInstancesRequest.cs` |
| `ActionDescribeAutoScalingInstancesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeAutoScalingInstancesRequest.cs` |
| `DescribeAutoScalingInstancesError` | `src/AmazonEc2AutoScaling/Errors/DescribeAutoScalingInstancesError.cs` |

### DescribeAutoScalingNotificationTypes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAutoScalingNotificationTypes(DescribeAutoScalingNotificationTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAutoScalingNotificationTypesError>> DescribeAutoScalingNotificationTypesAsResult(DescribeAutoScalingNotificationTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAutoScalingNotificationTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAutoScalingNotificationTypesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeAutoScalingNotificationTypesRequest.cs` |
| `ActionDescribeAutoScalingNotificationTypesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeAutoScalingNotificationTypesRequest.cs` |
| `DescribeAutoScalingNotificationTypesError` | `src/AmazonEc2AutoScaling/Errors/DescribeAutoScalingNotificationTypesError.cs` |

### DescribeInstanceRefreshes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceRefreshes(DescribeInstanceRefreshesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeInstanceRefreshesError>> DescribeInstanceRefreshesAsResult(DescribeInstanceRefreshesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInstanceRefreshesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstanceRefreshesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeInstanceRefreshesRequest.cs` |
| `ActionDescribeInstanceRefreshesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeInstanceRefreshesRequest.cs` |
| `DescribeInstanceRefreshesError` | `src/AmazonEc2AutoScaling/Errors/DescribeInstanceRefreshesError.cs` |

### DescribeLifecycleHookTypes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLifecycleHookTypes(DescribeLifecycleHookTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLifecycleHookTypesError>> DescribeLifecycleHookTypesAsResult(DescribeLifecycleHookTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLifecycleHookTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLifecycleHookTypesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeLifecycleHookTypesRequest.cs` |
| `ActionDescribeLifecycleHookTypesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeLifecycleHookTypesRequest.cs` |
| `DescribeLifecycleHookTypesError` | `src/AmazonEc2AutoScaling/Errors/DescribeLifecycleHookTypesError.cs` |

### DescribeMetricCollectionTypes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetricCollectionTypes(DescribeMetricCollectionTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetricCollectionTypesError>> DescribeMetricCollectionTypesAsResult(DescribeMetricCollectionTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetricCollectionTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetricCollectionTypesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeMetricCollectionTypesRequest.cs` |
| `ActionDescribeMetricCollectionTypesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeMetricCollectionTypesRequest.cs` |
| `DescribeMetricCollectionTypesError` | `src/AmazonEc2AutoScaling/Errors/DescribeMetricCollectionTypesError.cs` |

### DescribeScalingActivities

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScalingActivities(DescribeScalingActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeScalingActivitiesError>> DescribeScalingActivitiesAsResult(DescribeScalingActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeScalingActivitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScalingActivitiesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeScalingActivitiesRequest.cs` |
| `ActionDescribeScalingActivitiesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeScalingActivitiesRequest.cs` |
| `DescribeScalingActivitiesError` | `src/AmazonEc2AutoScaling/Errors/DescribeScalingActivitiesError.cs` |

### DescribeScalingPlanResources

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScalingPlanResources(DescribeScalingPlanResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeScalingPlanResourcesError>> DescribeScalingPlanResourcesAsResult(DescribeScalingPlanResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeScalingPlanResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScalingPlanResourcesOperationRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeScalingPlanResourcesOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonEc2AutoScaling/Models/Enums/XAmzTarget.cs` |
| `DescribeScalingPlanResourcesError` | `src/AmazonEc2AutoScaling/Errors/DescribeScalingPlanResourcesError.cs` |

### DescribeScalingProcessTypes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScalingProcessTypes(DescribeScalingProcessTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeScalingProcessTypesError>> DescribeScalingProcessTypesAsResult(DescribeScalingProcessTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeScalingProcessTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScalingProcessTypesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeScalingProcessTypesRequest.cs` |
| `ActionDescribeScalingProcessTypesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeScalingProcessTypesRequest.cs` |
| `DescribeScalingProcessTypesError` | `src/AmazonEc2AutoScaling/Errors/DescribeScalingProcessTypesError.cs` |

### DescribeTags

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTags(DescribeTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTagsError>> DescribeTagsAsResult(DescribeTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTagsRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeTagsRequest.cs` |
| `ActionDescribeTagsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeTagsRequest.cs` |
| `DescribeTagsError` | `src/AmazonEc2AutoScaling/Errors/DescribeTagsError.cs` |

### DescribeTerminationPolicyTypes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTerminationPolicyTypes(DescribeTerminationPolicyTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTerminationPolicyTypesError>> DescribeTerminationPolicyTypesAsResult(DescribeTerminationPolicyTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTerminationPolicyTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTerminationPolicyTypesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DescribeTerminationPolicyTypesRequest.cs` |
| `ActionDescribeTerminationPolicyTypesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeTerminationPolicyTypesRequest.cs` |
| `DescribeTerminationPolicyTypesError` | `src/AmazonEc2AutoScaling/Errors/DescribeTerminationPolicyTypesError.cs` |

### DetachInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DetachInstances(DetachInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachInstancesError>> DetachInstancesAsResult(DetachInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachInstancesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DetachInstancesRequest.cs` |
| `ActionDetachInstancesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDetachInstancesRequest.cs` |
| `DetachInstancesError` | `src/AmazonEc2AutoScaling/Errors/DetachInstancesError.cs` |

### DisableMetricsCollection

- **Auth**: `options.Sigv4`
- **Signature**: `DisableMetricsCollection(DisableMetricsCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableMetricsCollectionError>> DisableMetricsCollectionAsResult(DisableMetricsCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableMetricsCollectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableMetricsCollectionRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/DisableMetricsCollectionRequest.cs` |
| `ActionDisableMetricsCollectionRequest` | `src/AmazonEc2AutoScaling/Models/ActionDisableMetricsCollectionRequest.cs` |
| `DisableMetricsCollectionError` | `src/AmazonEc2AutoScaling/Errors/DisableMetricsCollectionError.cs` |

### EnableMetricsCollection

- **Auth**: `options.Sigv4`
- **Signature**: `EnableMetricsCollection(EnableMetricsCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnableMetricsCollectionError>> EnableMetricsCollectionAsResult(EnableMetricsCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableMetricsCollectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableMetricsCollectionRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/EnableMetricsCollectionRequest.cs` |
| `ActionEnableMetricsCollectionRequest` | `src/AmazonEc2AutoScaling/Models/ActionEnableMetricsCollectionRequest.cs` |
| `EnableMetricsCollectionError` | `src/AmazonEc2AutoScaling/Errors/EnableMetricsCollectionError.cs` |

### EnterStandby

- **Auth**: `options.Sigv4`
- **Signature**: `EnterStandby(EnterStandbyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnterStandbyError>> EnterStandbyAsResult(EnterStandbyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnterStandbyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnterStandbyRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/EnterStandbyRequest.cs` |
| `ActionEnterStandbyRequest` | `src/AmazonEc2AutoScaling/Models/ActionEnterStandbyRequest.cs` |
| `EnterStandbyError` | `src/AmazonEc2AutoScaling/Errors/EnterStandbyError.cs` |

### ExitStandby

- **Auth**: `options.Sigv4`
- **Signature**: `ExitStandby(ExitStandbyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ExitStandbyError>> ExitStandbyAsResult(ExitStandbyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExitStandbyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExitStandbyRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/ExitStandbyRequest.cs` |
| `ActionExitStandbyRequest` | `src/AmazonEc2AutoScaling/Models/ActionExitStandbyRequest.cs` |
| `ExitStandbyError` | `src/AmazonEc2AutoScaling/Errors/ExitStandbyError.cs` |

### GetPredictiveScalingForecast

- **Auth**: `options.Sigv4`
- **Signature**: `GetPredictiveScalingForecast(GetPredictiveScalingForecastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPredictiveScalingForecastError>> GetPredictiveScalingForecastAsResult(GetPredictiveScalingForecastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPredictiveScalingForecastError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPredictiveScalingForecastRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/GetPredictiveScalingForecastRequest.cs` |
| `ActionGetPredictiveScalingForecastRequest` | `src/AmazonEc2AutoScaling/Models/ActionGetPredictiveScalingForecastRequest.cs` |
| `GetPredictiveScalingForecastError` | `src/AmazonEc2AutoScaling/Errors/GetPredictiveScalingForecastError.cs` |

### GetScalingPlanResourceForecastData

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetScalingPlanResourceForecastData(GetScalingPlanResourceForecastDataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetScalingPlanResourceForecastDataError>> GetScalingPlanResourceForecastDataAsResult(GetScalingPlanResourceForecastDataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetScalingPlanResourceForecastDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScalingPlanResourceForecastDataOperationRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/GetScalingPlanResourceForecastDataOperationRequest.cs` |
| `XAmzTargetGetScalingPlanResourceForecastData` | `src/AmazonEc2AutoScaling/Models/Enums/XAmzTargetGetScalingPlanResourceForecastData.cs` |
| `GetScalingPlanResourceForecastDataError` | `src/AmazonEc2AutoScaling/Errors/GetScalingPlanResourceForecastDataError.cs` |

### LaunchInstances

- **Auth**: `options.Sigv4`
- **Signature**: `LaunchInstances(LaunchInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, LaunchInstancesApiError>> LaunchInstancesAsResult(LaunchInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<LaunchInstancesApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LaunchInstancesOperationRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/LaunchInstancesOperationRequest.cs` |
| `ActionLaunchInstancesRequest` | `src/AmazonEc2AutoScaling/Models/ActionLaunchInstancesRequest.cs` |
| `LaunchInstancesApiError` | `src/AmazonEc2AutoScaling/Errors/LaunchInstancesApiError.cs` |

### PutAccountSetting

- **Auth**: `options.Sigv4`
- **Signature**: `PutAccountSetting(PutAccountSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> PutAccountSettingAsResult(PutAccountSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PutAccountSettingRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/PutAccountSettingRequest.cs` |
| `ActionPutAccountSettingRequest` | `src/AmazonEc2AutoScaling/Models/ActionPutAccountSettingRequest.cs` |

### PutScalingPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutScalingPolicy(PutScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutScalingPolicyError>> PutScalingPolicyAsResult(PutScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutScalingPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutScalingPolicyRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/PutScalingPolicyRequest.cs` |
| `ActionPutScalingPolicyRequest` | `src/AmazonEc2AutoScaling/Models/ActionPutScalingPolicyRequest.cs` |
| `PutScalingPolicyError` | `src/AmazonEc2AutoScaling/Errors/PutScalingPolicyError.cs` |

### PutScheduledUpdateGroupAction

- **Auth**: `options.Sigv4`
- **Signature**: `PutScheduledUpdateGroupAction(PutScheduledUpdateGroupActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutScheduledUpdateGroupActionError>> PutScheduledUpdateGroupActionAsResult(PutScheduledUpdateGroupActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutScheduledUpdateGroupActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutScheduledUpdateGroupActionRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/PutScheduledUpdateGroupActionRequest.cs` |
| `ActionPutScheduledUpdateGroupActionRequest` | `src/AmazonEc2AutoScaling/Models/ActionPutScheduledUpdateGroupActionRequest.cs` |
| `PutScheduledUpdateGroupActionError` | `src/AmazonEc2AutoScaling/Errors/PutScheduledUpdateGroupActionError.cs` |

### RecordLifecycleActionHeartbeat

- **Auth**: `options.Sigv4`
- **Signature**: `RecordLifecycleActionHeartbeat(RecordLifecycleActionHeartbeatRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RecordLifecycleActionHeartbeatError>> RecordLifecycleActionHeartbeatAsResult(RecordLifecycleActionHeartbeatRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RecordLifecycleActionHeartbeatError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RecordLifecycleActionHeartbeatRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/RecordLifecycleActionHeartbeatRequest.cs` |
| `ActionRecordLifecycleActionHeartbeatRequest` | `src/AmazonEc2AutoScaling/Models/ActionRecordLifecycleActionHeartbeatRequest.cs` |
| `RecordLifecycleActionHeartbeatError` | `src/AmazonEc2AutoScaling/Errors/RecordLifecycleActionHeartbeatError.cs` |

### ResumeProcesses

- **Auth**: `options.Sigv4`
- **Signature**: `ResumeProcesses(ResumeProcessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ResumeProcessesError>> ResumeProcessesAsResult(ResumeProcessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResumeProcessesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeProcessesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/ResumeProcessesRequest.cs` |
| `ActionResumeProcessesRequest` | `src/AmazonEc2AutoScaling/Models/ActionResumeProcessesRequest.cs` |
| `ResumeProcessesError` | `src/AmazonEc2AutoScaling/Errors/ResumeProcessesError.cs` |

### RollbackInstanceRefresh

- **Auth**: `options.Sigv4`
- **Signature**: `RollbackInstanceRefresh(RollbackInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RollbackInstanceRefreshError>> RollbackInstanceRefreshAsResult(RollbackInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RollbackInstanceRefreshError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RollbackInstanceRefreshRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/RollbackInstanceRefreshRequest.cs` |
| `ActionRollbackInstanceRefreshRequest` | `src/AmazonEc2AutoScaling/Models/ActionRollbackInstanceRefreshRequest.cs` |
| `RollbackInstanceRefreshError` | `src/AmazonEc2AutoScaling/Errors/RollbackInstanceRefreshError.cs` |

### SetDesiredCapacity

- **Auth**: `options.Sigv4`
- **Signature**: `SetDesiredCapacity(SetDesiredCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetDesiredCapacityError>> SetDesiredCapacityAsResult(SetDesiredCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetDesiredCapacityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetDesiredCapacityRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/SetDesiredCapacityRequest.cs` |
| `ActionSetDesiredCapacityRequest` | `src/AmazonEc2AutoScaling/Models/ActionSetDesiredCapacityRequest.cs` |
| `SetDesiredCapacityError` | `src/AmazonEc2AutoScaling/Errors/SetDesiredCapacityError.cs` |

### SetInstanceHealth

- **Auth**: `options.Sigv4`
- **Signature**: `SetInstanceHealth(SetInstanceHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetInstanceHealthError>> SetInstanceHealthAsResult(SetInstanceHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetInstanceHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetInstanceHealthRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/SetInstanceHealthRequest.cs` |
| `ActionSetInstanceHealthRequest` | `src/AmazonEc2AutoScaling/Models/ActionSetInstanceHealthRequest.cs` |
| `SetInstanceHealthError` | `src/AmazonEc2AutoScaling/Errors/SetInstanceHealthError.cs` |

### SetInstanceProtection

- **Auth**: `options.Sigv4`
- **Signature**: `SetInstanceProtection(SetInstanceProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetInstanceProtectionError>> SetInstanceProtectionAsResult(SetInstanceProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetInstanceProtectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetInstanceProtectionRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/SetInstanceProtectionRequest.cs` |
| `ActionSetInstanceProtectionRequest` | `src/AmazonEc2AutoScaling/Models/ActionSetInstanceProtectionRequest.cs` |
| `SetInstanceProtectionError` | `src/AmazonEc2AutoScaling/Errors/SetInstanceProtectionError.cs` |

### StartInstanceRefresh

- **Auth**: `options.Sigv4`
- **Signature**: `StartInstanceRefresh(StartInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartInstanceRefreshError>> StartInstanceRefreshAsResult(StartInstanceRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartInstanceRefreshError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartInstanceRefreshRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/StartInstanceRefreshRequest.cs` |
| `ActionStartInstanceRefreshRequest` | `src/AmazonEc2AutoScaling/Models/ActionStartInstanceRefreshRequest.cs` |
| `StartInstanceRefreshError` | `src/AmazonEc2AutoScaling/Errors/StartInstanceRefreshError.cs` |

### SuspendProcesses

- **Auth**: `options.Sigv4`
- **Signature**: `SuspendProcesses(SuspendProcessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SuspendProcessesError>> SuspendProcessesAsResult(SuspendProcessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SuspendProcessesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuspendProcessesRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/SuspendProcessesRequest.cs` |
| `ActionSuspendProcessesRequest` | `src/AmazonEc2AutoScaling/Models/ActionSuspendProcessesRequest.cs` |
| `SuspendProcessesError` | `src/AmazonEc2AutoScaling/Errors/SuspendProcessesError.cs` |

### TerminateInstanceInAutoScalingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `TerminateInstanceInAutoScalingGroup(TerminateInstanceInAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TerminateInstanceInAutoScalingGroupError>> TerminateInstanceInAutoScalingGroupAsResult(TerminateInstanceInAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TerminateInstanceInAutoScalingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateInstanceInAutoScalingGroupRequest` | `src/AmazonEc2AutoScaling/Requests/Operations/TerminateInstanceInAutoScalingGroupRequest.cs` |
| `ActionTerminateInstanceInAutoScalingGroupRequest` | `src/AmazonEc2AutoScaling/Models/ActionTerminateInstanceInAutoScalingGroupRequest.cs` |
| `TerminateInstanceInAutoScalingGroupError` | `src/AmazonEc2AutoScaling/Errors/TerminateInstanceInAutoScalingGroupError.cs` |

