namespace KSeF.Client.Core.Models.Certificates
{
    /// <summary>
    /// Identyfikator kontekstu, do którego ograniczony jest certyfikat.
    /// </summary>
    public class CertificateContextIdentifier
    {
        /// <summary>
        /// Typ identyfikatora kontekstu.
        /// </summary>
        public CertificateContextIdentifierType Type { get; set; }

        /// <summary>
        /// Wartość identyfikatora kontekstu (NIP, identyfikator wewnętrzny <c>{nip}-{5_cyfr}</c> lub identyfikator dostawcy usług Peppol).
        /// </summary>
        public string Value { get; set; }
    }
}
