<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policy — operations

Accessor: `client.Policy` · Source: `src/AmazonEc2AutoScaling/Api/Policy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeletePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicy(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePolicyError>> DeletePolicyAsResult(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyRequest` | `src/AmazonEc2AutoScaling/Requests/Policy/DeletePolicyRequest.cs` |
| `ActionDeletePolicyRequest` | `src/AmazonEc2AutoScaling/Models/ActionDeletePolicyRequest.cs` |
| `DeletePolicyError` | `src/AmazonEc2AutoScaling/Errors/DeletePolicyError.cs` |

### DescribePolicies

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePolicies(DescribePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribePoliciesError>> DescribePoliciesAsResult(DescribePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePoliciesRequest` | `src/AmazonEc2AutoScaling/Requests/Policy/DescribePoliciesRequest.cs` |
| `ActionDescribePoliciesRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribePoliciesRequest.cs` |
| `DescribePoliciesError` | `src/AmazonEc2AutoScaling/Errors/DescribePoliciesError.cs` |

### ExecutePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `ExecutePolicy(ExecutePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ExecutePolicyError>> ExecutePolicyAsResult(ExecutePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecutePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecutePolicyRequest` | `src/AmazonEc2AutoScaling/Requests/Policy/ExecutePolicyRequest.cs` |
| `ActionExecutePolicyRequest` | `src/AmazonEc2AutoScaling/Models/ActionExecutePolicyRequest.cs` |
| `ExecutePolicyError` | `src/AmazonEc2AutoScaling/Errors/ExecutePolicyError.cs` |

