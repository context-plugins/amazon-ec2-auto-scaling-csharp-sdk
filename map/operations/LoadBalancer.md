<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoadBalancer — operations

Accessor: `client.LoadBalancer` · Source: `src/AmazonEc2AutoScaling/Api/LoadBalancer.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachLoadBalancers

- **Auth**: `options.Sigv4`
- **Signature**: `AttachLoadBalancers(AttachLoadBalancersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachLoadBalancersError>> AttachLoadBalancersAsResult(AttachLoadBalancersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachLoadBalancersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachLoadBalancersRequest` | `src/AmazonEc2AutoScaling/Requests/LoadBalancer/AttachLoadBalancersRequest.cs` |
| `ActionAttachLoadBalancersRequest` | `src/AmazonEc2AutoScaling/Models/ActionAttachLoadBalancersRequest.cs` |
| `AttachLoadBalancersError` | `src/AmazonEc2AutoScaling/Errors/AttachLoadBalancersError.cs` |

### DescribeLoadBalancers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLoadBalancers(DescribeLoadBalancersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLoadBalancersError>> DescribeLoadBalancersAsResult(DescribeLoadBalancersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLoadBalancersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLoadBalancersOperationRequest` | `src/AmazonEc2AutoScaling/Requests/LoadBalancer/DescribeLoadBalancersOperationRequest.cs` |
| `ActionDescribeLoadBalancersRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeLoadBalancersRequest.cs` |
| `DescribeLoadBalancersError` | `src/AmazonEc2AutoScaling/Errors/DescribeLoadBalancersError.cs` |

### DetachLoadBalancers

- **Auth**: `options.Sigv4`
- **Signature**: `DetachLoadBalancers(DetachLoadBalancersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachLoadBalancersError>> DetachLoadBalancersAsResult(DetachLoadBalancersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachLoadBalancersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachLoadBalancersRequest` | `src/AmazonEc2AutoScaling/Requests/LoadBalancer/DetachLoadBalancersRequest.cs` |
| `ActionDetachLoadBalancersRequest` | `src/AmazonEc2AutoScaling/Models/ActionDetachLoadBalancersRequest.cs` |
| `DetachLoadBalancersError` | `src/AmazonEc2AutoScaling/Errors/DetachLoadBalancersError.cs` |

