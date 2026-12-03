using KSeF.Client.Core.Infrastructure.Rest;
using KSeF.Client.Core.Interfaces.Clients;
using KSeF.Client.Core.Interfaces.Rest;
using KSeF.Client.Core.Models.InternalIds;
using KSeF.Client.Http.Helpers;
using System.Text;
using System.Text.RegularExpressions;

namespace KSeF.Client.Clients;

/// <inheritdoc />
public sealed class InternalIdsClient(IRestClient restClient, IRouteBuilder routeBuilder) : ClientBase(restClient, routeBuilder), IInternalIdsClient
{
    /// <inheritdoc />
    public Task CreateInternalIdAsync(CreateInternalIdRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        Guard.ThrowIfNull(request);
        Guard.ThrowIfNullOrWhiteSpace(accessToken);

        return ExecuteAsync(Routes.InternalIds.Root, request, accessToken, cancellationToken);
    }

    /// <inheritdoc />
    public Task UpdateInternalIdAsync(string internalId, UpdateInternalIdRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        Guard.ThrowIfNullOrWhiteSpace(internalId);
        Guard.ThrowIfNull(request);
        Guard.ThrowIfNullOrWhiteSpace(accessToken);

        return ExecuteAsync(Routes.InternalIds.ById(Uri.EscapeDataString(internalId)), request, accessToken, cancellationToken);
    }

    /// <inheritdoc />
    public Task<QueryInternalIdsResponse> QueryInternalIdsAsync(
        QueryInternalIdsRequest request,
        string accessToken,
        int? pageSize = null,
        string continuationToken = null,
        CancellationToken cancellationToken = default)
    {
        Guard.ThrowIfNullOrWhiteSpace(accessToken);

        StringBuilder urlBuilder = new(Routes.InternalIds.Query);
        PaginationHelper.AppendPagination(null, pageSize, urlBuilder);

        return ExecuteAsync<QueryInternalIdsResponse, QueryInternalIdsRequest>(
            urlBuilder.ToString(),
            request ?? new QueryInternalIdsRequest(),
            accessToken,
            !string.IsNullOrWhiteSpace(continuationToken)
                ? new Dictionary<string, string> { { "x-continuation-token", Regex.Unescape(continuationToken) } }
                : null,
            cancellationToken);
    }
}
