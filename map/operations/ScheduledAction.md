<!-- Generated file — do not edit; regenerated with the SDK. -->

# ScheduledAction — operations

Accessor: `client.ScheduledAction` · Source: `src/AmazonEc2AutoScaling/Api/ScheduledAction.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchDeleteScheduledAction

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteScheduledAction(BatchDeleteScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchDeleteScheduledActionError>> BatchDeleteScheduledActionAsResult(BatchDeleteScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteScheduledActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteScheduledActionRequest` | `src/AmazonEc2AutoScaling/Requests/ScheduledAction/BatchDeleteScheduledActionRequest.cs` |
| `ActionBatchDeleteScheduledActionRequest` | `src/AmazonEc2AutoScaling/Models/ActionBatchDeleteScheduledActionRequest.cs` |
| `BatchDeleteScheduledActionError` | `src/AmazonEc2AutoScaling/Errors/BatchDeleteScheduledActionError.cs` |

### DeleteScheduledAction

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScheduledAction(DeleteScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteScheduledActionError>> DeleteScheduledActionAsResult(DeleteScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteScheduledActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScheduledActionRequest` | `src/AmazonEc2AutoScaling/Requests/ScheduledAction/DeleteScheduledActionRequest.cs` |
| `ActionDeleteScheduledActionRequest` | `src/AmazonEc2AutoScaling/Models/ActionDeleteScheduledActionRequest.cs` |
| `DeleteScheduledActionError` | `src/AmazonEc2AutoScaling/Errors/DeleteScheduledActionError.cs` |

### DescribeScheduledActions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScheduledActions(DescribeScheduledActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeScheduledActionsError>> DescribeScheduledActionsAsResult(DescribeScheduledActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeScheduledActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScheduledActionsRequest` | `src/AmazonEc2AutoScaling/Requests/ScheduledAction/DescribeScheduledActionsRequest.cs` |
| `ActionDescribeScheduledActionsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeScheduledActionsRequest.cs` |
| `DescribeScheduledActionsError` | `src/AmazonEc2AutoScaling/Errors/DescribeScheduledActionsError.cs` |

