using KSeF.Client.Api.Builders.Certificates;
using KSeF.Client.Core.Models.Authorization;
using KSeF.Client.Core.Models.Certificates;
using KSeF.Client.Tests.Utils;

namespace KSeF.Client.Tests.Core.E2E.Certificates;

/// <summary>
/// E2E dla rozszerzeń kontraktu certyfikatów o identyfikator kontekstu:
/// parametry <c>contextIdentifierType</c>/<c>contextIdentifierValue</c> w <c>GET /certificates/enrollments/data</c>,
/// filtr <c>contextIdentifierValue</c> w <c>POST /certificates/query</c> oraz pole <c>contextIdentifier</c> w odpowiedzi.
/// </summary>
[Collection("CertificateScenarioE2ECollection")]
public class CertificateContextIdentifierE2ETests : TestBase
{
    private const string BaseCertificateName = "E2E Ctx Cert";

    /// <summary>
    /// Pobranie danych do CSR dla jawnie wskazanego kontekstu NIP zwraca te same dane co wywołanie bez kontekstu.
    /// </summary>
    [Fact]
    public async Task GetCertificateEnrollmentDataAsync_WithNipContext_ReturnsEnrollmentData()
    {
        // Arrange
        string nip = MiscellaneousUtils.GetRandomNip();
        AuthenticationOperationStatusResponse auth = await AuthenticationUtils.AuthenticateAsync(AuthorizationClient, nip);
        string accessToken = auth.AccessToken.Token;

        CertificateEnrollmentsInfoResponse withoutContext = await KsefClient.GetCertificateEnrollmentDataAsync(accessToken, CancellationToken);

        // Act
        CertificateEnrollmentsInfoResponse withContext = await KsefClient.GetCertificateEnrollmentDataAsync(
            accessToken,
            CertificateContextIdentifierType.Nip,
            nip,
            CancellationToken);

        // Assert
        Assert.NotNull(withContext);
        Assert.False(string.IsNullOrWhiteSpace(withContext.CommonName));
        Assert.False(string.IsNullOrWhiteSpace(withContext.CountryName));
        Assert.Equal(withoutContext.CommonName, withContext.CommonName);
        Assert.Equal(withoutContext.CountryName, withContext.CountryName);
    }

    /// <summary>
    /// Wystawienie certyfikatu i wyszukanie go po identyfikatorze kontekstu.
    /// Kroki:
    /// 1) Logowanie dla losowego NIP
    /// 2) Pobranie danych do CSR dla kontekstu NIP i wygenerowanie CSR (ECDSA)
    /// 3) Wysłanie wniosku i polling do uzyskania numeru seryjnego
    /// 4) Zapytanie o metadane z filtrem contextIdentifierValue = NIP
    /// 5) Weryfikacja, że certyfikat jest na liście i zwraca contextIdentifier
    /// 6) Sprzątanie: unieważnienie certyfikatu
    /// </summary>
    [Fact]
    public async Task GetCertificateMetadataListAsync_FilteredByContextIdentifierValue_ReturnsCertificateWithContextIdentifier()
    {
        // Krok 1)
        string nip = MiscellaneousUtils.GetRandomNip();
        AuthenticationOperationStatusResponse auth = await AuthenticationUtils.AuthenticateAsync(AuthorizationClient, nip);
        string accessToken = auth.AccessToken.Token;

        // Krok 2)
        CertificateEnrollmentsInfoResponse enrollmentInfo = await KsefClient.GetCertificateEnrollmentDataAsync(
            accessToken,
            CertificateContextIdentifierType.Nip,
            nip,
            CancellationToken);
        Assert.False(string.IsNullOrWhiteSpace(enrollmentInfo.OrganizationalUnitName));
        (string csr, string _) = CryptographyService.GenerateCsrWithEcdsa(enrollmentInfo);

        string certificateName = $"{BaseCertificateName} {Guid.NewGuid():N}";

        // Krok 3)
        SendCertificateEnrollmentRequest request = SendCertificateEnrollmentRequestBuilder
            .Create()
            .WithCertificateName(certificateName)
            .WithCertificateType(CertificateType.Authentication)
            .WithCsr(csr)
            .Build();

        CertificateEnrollmentResponse enrollmentResponse = await KsefClient.SendCertificateEnrollmentAsync(request, accessToken, CancellationToken);
        Assert.False(string.IsNullOrWhiteSpace(enrollmentResponse.ReferenceNumber));

        CertificateEnrollmentStatusResponse status = await AsyncPollingUtils.PollAsync(
            async () => await KsefClient.GetCertificateEnrollmentStatusAsync(enrollmentResponse.ReferenceNumber, accessToken, CancellationToken).ConfigureAwait(false),
            result => result is not null && !string.IsNullOrWhiteSpace(result.CertificateSerialNumber),
            cancellationToken: CancellationToken);
        string serialNumber = status.CertificateSerialNumber;

        try
        {
            // Krok 4)
            CertificateMetadataListRequest metadataQuery = GetCertificateMetadataListRequestBuilder
                .Create()
                .WithContextIdentifier(CertificateContextIdentifierType.Nip, nip)
                .Build();

            CertificateMetadataListResponse metadataList = await KsefClient.GetCertificateMetadataListAsync(
                accessToken,
                metadataQuery,
                pageSize: 50,
                pageOffset: 0,
                cancellationToken: CancellationToken);

            // Krok 5)
            Assert.NotNull(metadataList?.Certificates);
            CertificateInfo certificate = Assert.Single(metadataList.Certificates, c => c.CertificateSerialNumber == serialNumber);
            Assert.Equal(certificateName, certificate.Name);
            Assert.NotNull(certificate.ContextIdentifier);
            Assert.Equal(CertificateContextIdentifierType.Nip, certificate.ContextIdentifier.Type);
            Assert.Equal(nip, certificate.ContextIdentifier.Value);
            Assert.All(metadataList.Certificates, c => Assert.StartsWith(nip, c.ContextIdentifier?.Value ?? string.Empty));
        }
        finally
        {
            // Krok 6)
            await KsefClient.RevokeCertificateAsync(
                RevokeCertificateRequestBuilder
                    .Create()
                    .WithRevocationReason(CertificateRevocationReason.KeyCompromise)
                    .Build(),
                serialNumber,
                accessToken,
                CancellationToken);
        }
    }
}
