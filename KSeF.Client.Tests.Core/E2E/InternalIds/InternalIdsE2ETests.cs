#nullable enable
using KSeF.Client.Core.Exceptions;
using KSeF.Client.Core.Models.Authorization;
using KSeF.Client.Core.Models.InternalIds;
using KSeF.Client.Tests.Utils;

namespace KSeF.Client.Tests.Core.E2E.InternalIds;

/// <summary>
/// E2E dla identyfikatorów wewnętrznych: utworzenie, wyszukanie, aktualizacja nazwy.
/// </summary>
public class InternalIdsE2ETests : TestBase
{
    private const string InternalIdAlreadyExistsCode = "27001";

    private readonly string _nip;
    private readonly string _accessToken;

    public InternalIdsE2ETests()
    {
        _nip = MiscellaneousUtils.GetRandomNip();
        AuthenticationOperationStatusResponse auth = AuthenticationUtils
            .AuthenticateAsync(AuthorizationClient, _nip)
            .GetAwaiter()
            .GetResult();
        _accessToken = auth.AccessToken.Token;
    }

    /// <summary>
    /// Pełny cykl: utworzenie identyfikatora → odczyt listy (filtr po id) → zmiana nazwy → ponowny odczyt.
    /// </summary>
    [Fact]
    public async Task InternalId_CreateQueryUpdate_ReflectsChanges()
    {
        // Arrange
        string internalId = MiscellaneousUtils.GenerateInternalIdentifier(_nip);
        const string initialName = "Jednostka E2E";
        const string updatedName = "Jednostka E2E po zmianie";

        // Act 1) Utworzenie
        await InternalIdsClient.CreateInternalIdAsync(
            new CreateInternalIdRequest { Id = internalId, Name = initialName },
            _accessToken,
            CancellationToken);

        // Assert 1) Identyfikator widoczny na liście
        InternalId created = await WaitForInternalIdAsync(internalId, initialName);
        Assert.NotEqual(default, created.DateCreated);

        // Act 2) Zmiana nazwy
        await InternalIdsClient.UpdateInternalIdAsync(
            internalId,
            new UpdateInternalIdRequest { Name = updatedName },
            _accessToken,
            CancellationToken);

        // Assert 2) Nazwa zaktualizowana
        InternalId updated = await WaitForInternalIdAsync(internalId, updatedName);
        Assert.Equal(created.DateCreated, updated.DateCreated);
    }

    /// <summary>
    /// Ponowne utworzenie tego samego identyfikatora kończy się błędem „Identyfikator wewnętrzny już istnieje”.
    /// </summary>
    [Fact]
    public async Task CreateInternalIdAsync_Duplicate_ThrowsAlreadyExists()
    {
        // Arrange
        string internalId = MiscellaneousUtils.GenerateInternalIdentifier(_nip);
        CreateInternalIdRequest request = new() { Id = internalId, Name = "Duplikat E2E" };
        await InternalIdsClient.CreateInternalIdAsync(request, _accessToken, CancellationToken);

        // Act
        KsefApiException exception = await Assert.ThrowsAsync<KsefApiException>(
            () => InternalIdsClient.CreateInternalIdAsync(request, _accessToken, CancellationToken));

        // Assert
        Assert.Contains(InternalIdAlreadyExistsCode, exception.Message);
    }

    /// <summary>
    /// Zapytanie bez filtrów (z paginacją) zwraca utworzone identyfikatory kontekstu.
    /// </summary>
    [Fact]
    public async Task QueryInternalIdsAsync_WithoutFilters_ReturnsCreatedIds()
    {
        // Arrange
        string first = MiscellaneousUtils.GenerateInternalIdentifier(_nip, "1111");
        string second = MiscellaneousUtils.GenerateInternalIdentifier(_nip, "2222");
        await InternalIdsClient.CreateInternalIdAsync(new CreateInternalIdRequest { Id = first, Name = "Jednostka 1" }, _accessToken, CancellationToken);
        await InternalIdsClient.CreateInternalIdAsync(new CreateInternalIdRequest { Id = second, Name = "Jednostka 2" }, _accessToken, CancellationToken);

        // Act
        List<InternalId> all = await AsyncPollingUtils.PollAsync(
            QueryAllInternalIdsAsync,
            result => result.Any(x => x.Id == first) && result.Any(x => x.Id == second),
            cancellationToken: CancellationToken);

        // Assert
        Assert.Contains(all, x => x.Id == first && x.Name == "Jednostka 1");
        Assert.Contains(all, x => x.Id == second && x.Name == "Jednostka 2");
    }

    private async Task<List<InternalId>> QueryAllInternalIdsAsync()
    {
        List<InternalId> all = [];
        string? continuationToken = null;
        do
        {
            QueryInternalIdsResponse page = await InternalIdsClient.QueryInternalIdsAsync(null, _accessToken, 10, continuationToken, CancellationToken).ConfigureAwait(false);
            Assert.NotNull(page);
            all.AddRange(page.InternalIds ?? []);
            continuationToken = page.ContinuationToken;
        }
        while (!string.IsNullOrWhiteSpace(continuationToken));

        return all;
    }

    private async Task<InternalId> WaitForInternalIdAsync(string internalId, string expectedName)
    {
        QueryInternalIdsResponse response = await AsyncPollingUtils.PollAsync(
            () => InternalIdsClient.QueryInternalIdsAsync(new QueryInternalIdsRequest { Id = internalId }, _accessToken, cancellationToken: CancellationToken),
            result => result?.InternalIds?.Any(x => x.Id == internalId && x.Name == expectedName) == true,
            cancellationToken: CancellationToken).ConfigureAwait(false);

        return response.InternalIds.Single(x => x.Id == internalId);
    }
}
