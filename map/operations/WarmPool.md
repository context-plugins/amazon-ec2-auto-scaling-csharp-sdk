<!-- Generated file — do not edit; regenerated with the SDK. -->

# WarmPool — operations

Accessor: `client.WarmPool` · Source: `src/AmazonEc2AutoScaling/Api/WarmPool.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteWarmPool

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWarmPool(DeleteWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteWarmPoolError>> DeleteWarmPoolAsResult(DeleteWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWarmPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWarmPoolRequest` | `src/AmazonEc2AutoScaling/Requests/WarmPool/DeleteWarmPoolRequest.cs` |
| `ActionDeleteWarmPoolRequest` | `src/AmazonEc2AutoScaling/Models/ActionDeleteWarmPoolRequest.cs` |
| `DeleteWarmPoolError` | `src/AmazonEc2AutoScaling/Errors/DeleteWarmPoolError.cs` |

### DescribeWarmPool

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeWarmPool(DescribeWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeWarmPoolError>> DescribeWarmPoolAsResult(DescribeWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeWarmPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeWarmPoolRequest` | `src/AmazonEc2AutoScaling/Requests/WarmPool/DescribeWarmPoolRequest.cs` |
| `ActionDescribeWarmPoolRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeWarmPoolRequest.cs` |
| `DescribeWarmPoolError` | `src/AmazonEc2AutoScaling/Errors/DescribeWarmPoolError.cs` |

### PutWarmPool

- **Auth**: `options.Sigv4`
- **Signature**: `PutWarmPool(PutWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutWarmPoolError>> PutWarmPoolAsResult(PutWarmPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutWarmPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutWarmPoolRequest` | `src/AmazonEc2AutoScaling/Requests/WarmPool/PutWarmPoolRequest.cs` |
| `ActionPutWarmPoolRequest` | `src/AmazonEc2AutoScaling/Models/ActionPutWarmPoolRequest.cs` |
| `PutWarmPoolError` | `src/AmazonEc2AutoScaling/Errors/PutWarmPoolError.cs` |

