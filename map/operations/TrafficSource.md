<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrafficSource — operations

Accessor: `client.TrafficSource` · Source: `src/AmazonEc2AutoScaling/Api/TrafficSource.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachTrafficSources

- **Auth**: `options.Sigv4`
- **Signature**: `AttachTrafficSources(AttachTrafficSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachTrafficSourcesError>> AttachTrafficSourcesAsResult(AttachTrafficSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachTrafficSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachTrafficSourcesRequest` | `src/AmazonEc2AutoScaling/Requests/TrafficSource/AttachTrafficSourcesRequest.cs` |
| `ActionAttachTrafficSourcesRequest` | `src/AmazonEc2AutoScaling/Models/ActionAttachTrafficSourcesRequest.cs` |
| `AttachTrafficSourcesError` | `src/AmazonEc2AutoScaling/Errors/AttachTrafficSourcesError.cs` |

### DescribeTrafficSources

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrafficSources(DescribeTrafficSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTrafficSourcesError>> DescribeTrafficSourcesAsResult(DescribeTrafficSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTrafficSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTrafficSourcesOperationRequest` | `src/AmazonEc2AutoScaling/Requests/TrafficSource/DescribeTrafficSourcesOperationRequest.cs` |
| `ActionDescribeTrafficSourcesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeTrafficSourcesRequest.cs` |
| `DescribeTrafficSourcesError` | `src/AmazonEc2AutoScaling/Errors/DescribeTrafficSourcesError.cs` |

### DetachTrafficSources

- **Auth**: `options.Sigv4`
- **Signature**: `DetachTrafficSources(DetachTrafficSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachTrafficSourcesError>> DetachTrafficSourcesAsResult(DetachTrafficSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachTrafficSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachTrafficSourcesRequest` | `src/AmazonEc2AutoScaling/Requests/TrafficSource/DetachTrafficSourcesRequest.cs` |
| `ActionDetachTrafficSourcesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDetachTrafficSourcesRequest.cs` |
| `DetachTrafficSourcesError` | `src/AmazonEc2AutoScaling/Errors/DetachTrafficSourcesError.cs` |

