<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoadBalancerTargetGroup — operations

Accessor: `client.LoadBalancerTargetGroup` · Source: `src/AmazonEc2AutoScaling/Api/LoadBalancerTargetGroup.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachLoadBalancerTargetGroups

- **Auth**: `options.Sigv4`
- **Signature**: `AttachLoadBalancerTargetGroups(AttachLoadBalancerTargetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachLoadBalancerTargetGroupsError>> AttachLoadBalancerTargetGroupsAsResult(AttachLoadBalancerTargetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachLoadBalancerTargetGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachLoadBalancerTargetGroupsRequest` | `src/AmazonEc2AutoScaling/Requests/LoadBalancerTargetGroup/AttachLoadBalancerTargetGroupsRequest.cs` |
| `ActionAttachLoadBalancerTargetGroupsRequest` | `src/AmazonEc2AutoScaling/Models/ActionAttachLoadBalancerTargetGroupsRequest.cs` |
| `AttachLoadBalancerTargetGroupsError` | `src/AmazonEc2AutoScaling/Errors/AttachLoadBalancerTargetGroupsError.cs` |

### DescribeLoadBalancerTargetGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLoadBalancerTargetGroups(DescribeLoadBalancerTargetGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLoadBalancerTargetGroupsError>> DescribeLoadBalancerTargetGroupsAsResult(DescribeLoadBalancerTargetGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLoadBalancerTargetGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLoadBalancerTargetGroupsOperationRequest` | `src/AmazonEc2AutoScaling/Requests/LoadBalancerTargetGroup/DescribeLoadBalancerTargetGroupsOperationRequest.cs` |
| `ActionDescribeLoadBalancerTargetGroupsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeLoadBalancerTargetGroupsRequest.cs` |
| `DescribeLoadBalancerTargetGroupsError` | `src/AmazonEc2AutoScaling/Errors/DescribeLoadBalancerTargetGroupsError.cs` |

### DetachLoadBalancerTargetGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DetachLoadBalancerTargetGroups(DetachLoadBalancerTargetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachLoadBalancerTargetGroupsError>> DetachLoadBalancerTargetGroupsAsResult(DetachLoadBalancerTargetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachLoadBalancerTargetGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachLoadBalancerTargetGroupsRequest` | `src/AmazonEc2AutoScaling/Requests/LoadBalancerTargetGroup/DetachLoadBalancerTargetGroupsRequest.cs` |
| `ActionDetachLoadBalancerTargetGroupsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDetachLoadBalancerTargetGroupsRequest.cs` |
| `DetachLoadBalancerTargetGroupsError` | `src/AmazonEc2AutoScaling/Errors/DetachLoadBalancerTargetGroupsError.cs` |

