<!-- Generated file — do not edit; regenerated with the SDK. -->

# LifecycleHookApi — operations

Accessor: `client.LifecycleHookApi` · Source: `src/AmazonEc2AutoScaling/Api/LifecycleHookApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteLifecycleHook

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLifecycleHook(DeleteLifecycleHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLifecycleHookError>> DeleteLifecycleHookAsResult(DeleteLifecycleHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLifecycleHookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLifecycleHookRequest` | `src/AmazonEc2AutoScaling/Requests/LifecycleHookApi/DeleteLifecycleHookRequest.cs` |
| `ActionDeleteLifecycleHookRequest` | `src/AmazonEc2AutoScaling/Models/ActionDeleteLifecycleHookRequest.cs` |
| `DeleteLifecycleHookError` | `src/AmazonEc2AutoScaling/Errors/DeleteLifecycleHookError.cs` |

### DescribeLifecycleHooks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLifecycleHooks(DescribeLifecycleHooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLifecycleHooksError>> DescribeLifecycleHooksAsResult(DescribeLifecycleHooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLifecycleHooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLifecycleHooksRequest` | `src/AmazonEc2AutoScaling/Requests/LifecycleHookApi/DescribeLifecycleHooksRequest.cs` |
| `ActionDescribeLifecycleHooksRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeLifecycleHooksRequest.cs` |
| `DescribeLifecycleHooksError` | `src/AmazonEc2AutoScaling/Errors/DescribeLifecycleHooksError.cs` |

### PutLifecycleHook

- **Auth**: `options.Sigv4`
- **Signature**: `PutLifecycleHook(PutLifecycleHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutLifecycleHookError>> PutLifecycleHookAsResult(PutLifecycleHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutLifecycleHookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLifecycleHookRequest` | `src/AmazonEc2AutoScaling/Requests/LifecycleHookApi/PutLifecycleHookRequest.cs` |
| `ActionPutLifecycleHookRequest` | `src/AmazonEc2AutoScaling/Models/ActionPutLifecycleHookRequest.cs` |
| `PutLifecycleHookError` | `src/AmazonEc2AutoScaling/Errors/PutLifecycleHookError.cs` |

