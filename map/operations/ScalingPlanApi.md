<!-- Generated file — do not edit; regenerated with the SDK. -->

# ScalingPlanApi — operations

Accessor: `client.ScalingPlanApi` · Source: `src/AmazonEc2AutoScaling/Api/ScalingPlanApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateScalingPlan

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateScalingPlan(CreateScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateScalingPlanError>> CreateScalingPlanAsResult(CreateScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScalingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScalingPlanOperationRequest` | `src/AmazonEc2AutoScaling/Requests/ScalingPlanApi/CreateScalingPlanOperationRequest.cs` |
| `XAmzTargetAutoScalingScalingPlanApi` | `src/AmazonEc2AutoScaling/Models/Enums/XAmzTargetAutoScalingScalingPlanApi.cs` |
| `CreateScalingPlanError` | `src/AmazonEc2AutoScaling/Errors/CreateScalingPlanError.cs` |

### DeleteScalingPlan

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScalingPlan(DeleteScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteScalingPlanError>> DeleteScalingPlanAsResult(DeleteScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteScalingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScalingPlanOperationRequest` | `src/AmazonEc2AutoScaling/Requests/ScalingPlanApi/DeleteScalingPlanOperationRequest.cs` |
| `XAmzTargetDeleteScalingPlan` | `src/AmazonEc2AutoScaling/Models/Enums/XAmzTargetDeleteScalingPlan.cs` |
| `DeleteScalingPlanError` | `src/AmazonEc2AutoScaling/Errors/DeleteScalingPlanError.cs` |

### DescribeScalingPlans

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScalingPlans(DescribeScalingPlansOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeScalingPlansError>> DescribeScalingPlansAsResult(DescribeScalingPlansOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeScalingPlansError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScalingPlansOperationRequest` | `src/AmazonEc2AutoScaling/Requests/ScalingPlanApi/DescribeScalingPlansOperationRequest.cs` |
| `XAmzTargetDescribeScalingPlans` | `src/AmazonEc2AutoScaling/Models/Enums/XAmzTargetDescribeScalingPlans.cs` |
| `DescribeScalingPlansError` | `src/AmazonEc2AutoScaling/Errors/DescribeScalingPlansError.cs` |

### UpdateScalingPlan

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateScalingPlan(UpdateScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateScalingPlanError>> UpdateScalingPlanAsResult(UpdateScalingPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScalingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScalingPlanOperationRequest` | `src/AmazonEc2AutoScaling/Requests/ScalingPlanApi/UpdateScalingPlanOperationRequest.cs` |
| `XAmzTargetUpdateScalingPlan` | `src/AmazonEc2AutoScaling/Models/Enums/XAmzTargetUpdateScalingPlan.cs` |
| `UpdateScalingPlanError` | `src/AmazonEc2AutoScaling/Errors/UpdateScalingPlanError.cs` |

