namespace KSeF.Client.Core.Infrastructure.Rest;

/// <summary>
/// Nazwy nagłówków odpowiedzi HTTP zwracanych przez API KSeF.
/// </summary>
/// <remarks>
/// Wartości są <c>static readonly</c>, a nie <c>const</c>, aby ewentualna zmiana nazwy nagłówka po stronie API
/// nie wymagała rekompilacji kodu integratora (stałe <c>const</c> są wkompilowywane w assembly wywołującego).
/// </remarks>
public static class KsefHeaderNames
{
    /// <summary>
    /// Ostrzeżenia systemowe API KSeF (np. zapowiedź przerwy technicznej).
    /// </summary>
    public static readonly string SystemWarning = "X-System-Warning";

    /// <summary>
    /// Skrót SHA-256 (Base64) zwracanego dokumentu (faktura, UPO).
    /// </summary>
    public static readonly string ContentHash = "x-ms-meta-hash";

    /// <summary>
    /// Data przyjęcia faktury do KSeF, zwracana przez <c>GET /invoices/ksef/{ksefNumber}</c>.
    /// </summary>
    public static readonly string AcquisitionDate = "x-ms-meta-acquisition-date";

    /// <summary>
    /// Data trwałego zapisu faktury w repozytorium KSeF, zwracana przez <c>GET /invoices/ksef/{ksefNumber}</c>.
    /// </summary>
    public static readonly string PermanentStorageDate = "x-ms-meta-permanent-storage-date";
}
