<!-- Generated file — do not edit; regenerated with the SDK. -->

# AutoScalingGroupApi — operations

Accessor: `client.AutoScalingGroupApi` · Source: `src/AmazonEc2AutoScaling/Api/AutoScalingGroupApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAutoScalingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAutoScalingGroup(CreateAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateAutoScalingGroupError>> CreateAutoScalingGroupAsResult(CreateAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAutoScalingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAutoScalingGroupRequest` | `src/AmazonEc2AutoScaling/Requests/AutoScalingGroupApi/CreateAutoScalingGroupRequest.cs` |
| `ActionCreateAutoScalingGroupRequest` | `src/AmazonEc2AutoScaling/Models/ActionCreateAutoScalingGroupRequest.cs` |
| `CreateAutoScalingGroupError` | `src/AmazonEc2AutoScaling/Errors/CreateAutoScalingGroupError.cs` |

### DeleteAutoScalingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAutoScalingGroup(DeleteAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAutoScalingGroupError>> DeleteAutoScalingGroupAsResult(DeleteAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAutoScalingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAutoScalingGroupRequest` | `src/AmazonEc2AutoScaling/Requests/AutoScalingGroupApi/DeleteAutoScalingGroupRequest.cs` |
| `ActionDeleteAutoScalingGroupRequest` | `src/AmazonEc2AutoScaling/Models/ActionDeleteAutoScalingGroupRequest.cs` |
| `DeleteAutoScalingGroupError` | `src/AmazonEc2AutoScaling/Errors/DeleteAutoScalingGroupError.cs` |

### DescribeAutoScalingGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAutoScalingGroups(DescribeAutoScalingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAutoScalingGroupsError>> DescribeAutoScalingGroupsAsResult(DescribeAutoScalingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAutoScalingGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAutoScalingGroupsRequest` | `src/AmazonEc2AutoScaling/Requests/AutoScalingGroupApi/DescribeAutoScalingGroupsRequest.cs` |
| `ActionDescribeAutoScalingGroupsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeAutoScalingGroupsRequest.cs` |
| `DescribeAutoScalingGroupsError` | `src/AmazonEc2AutoScaling/Errors/DescribeAutoScalingGroupsError.cs` |

### UpdateAutoScalingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAutoScalingGroup(UpdateAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateAutoScalingGroupError>> UpdateAutoScalingGroupAsResult(UpdateAutoScalingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAutoScalingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAutoScalingGroupRequest` | `src/AmazonEc2AutoScaling/Requests/AutoScalingGroupApi/UpdateAutoScalingGroupRequest.cs` |
| `ActionUpdateAutoScalingGroupRequest` | `src/AmazonEc2AutoScaling/Models/ActionUpdateAutoScalingGroupRequest.cs` |
| `UpdateAutoScalingGroupError` | `src/AmazonEc2AutoScaling/Errors/UpdateAutoScalingGroupError.cs` |

