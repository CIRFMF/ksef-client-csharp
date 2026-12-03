using KSeF.Client.Core.Exceptions;
using KSeF.Client.Core.Models.InternalIds;
using System.Threading;
using System.Threading.Tasks;

namespace KSeF.Client.Core.Interfaces.Clients
{
    /// <summary>
    /// Operacje sekcji „Identyfikatory wewnętrzne".
    /// Wymagane jedno z uprawnień: <c>Owner</c>, <c>SubunitManage</c>.
    /// </summary>
    public interface IInternalIdsClient
    {
        /// <summary>
        /// POST /internal-ids — utworzenie identyfikatora wewnętrznego dla kontekstu NIP.
        /// </summary>
        /// <param name="request"><see cref="CreateInternalIdRequest"/></param>
        /// <param name="accessToken">Access token</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="KsefApiException">Nieprawidłowe żądanie, np. identyfikator już istnieje (27001) lub NIP z identyfikatora nie zgadza się z NIP z kontekstu (27002). (400 Bad request)</exception>
        Task CreateInternalIdAsync(CreateInternalIdRequest request, string accessToken, CancellationToken cancellationToken = default);

        /// <summary>
        /// POST /internal-ids/{internalId} — aktualizacja nazwy jednostki identyfikatora wewnętrznego.
        /// </summary>
        /// <param name="internalId">Identyfikator wewnętrzny.</param>
        /// <param name="request"><see cref="UpdateInternalIdRequest"/></param>
        /// <param name="accessToken">Access token</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="KsefApiException">Nieprawidłowe żądanie, np. identyfikator nie został znaleziony (27003). (400 Bad request)</exception>
        Task UpdateInternalIdAsync(string internalId, UpdateInternalIdRequest request, string accessToken, CancellationToken cancellationToken = default);

        /// <summary>
        /// POST /internal-ids/query — pobranie listy identyfikatorów wewnętrznych zdefiniowanych dla kontekstu NIP.
        /// </summary>
        /// <param name="request">Kryteria filtrowania; <c>null</c> oznacza brak filtrów.</param>
        /// <param name="accessToken">Access token</param>
        /// <param name="pageSize">Rozmiar strony wyników (10–100).</param>
        /// <param name="continuationToken">Token kontynuacji, jeśli jest dostępny.</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns><see cref="QueryInternalIdsResponse"/></returns>
        Task<QueryInternalIdsResponse> QueryInternalIdsAsync(
            QueryInternalIdsRequest request,
            string accessToken,
            int? pageSize = null,
            string continuationToken = null,
            CancellationToken cancellationToken = default);
    }
}
