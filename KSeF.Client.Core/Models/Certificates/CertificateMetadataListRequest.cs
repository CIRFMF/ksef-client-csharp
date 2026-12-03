using System;

namespace KSeF.Client.Core.Models.Certificates
{
    /// <summary>
    /// Kryteria wyszukiwania certyfikatów. Brak kryteriów zwraca nieprzefiltrowaną listę.
    /// </summary>
    public class CertificateMetadataListRequest
    {
        /// <summary>
        /// Numer seryjny certyfikatu (dokładne dopasowanie).
        /// </summary>
        public string CertificateSerialNumber { get; set; }
       
        /// <summary>
        /// Nazwa własna certyfikatu (zwracane są certyfikaty, których nazwa zawiera podany ciąg znaków).
        /// </summary>
        public string Name { get; set; }
       
        /// <summary>
        /// Typ certyfikatu KSeF.
        /// </summary>
        public CertificateType? Type { get; set; }
       
        /// <summary>
        /// Status certyfikatu.
        /// </summary>
        public CertificateStatusEnum? Status { get; set; }
        
        /// <summary>
        /// Zwraca certyfikaty, które wygasają po podanej dacie.
        /// </summary>
        public DateTimeOffset? ExpiresAfter { get; set; }
        
        /// <summary>
        /// Typ identyfikatora kontekstu. Wymagany razem z <see cref="ContextIdentifierValue"/>.
        /// </summary>
        public CertificateContextIdentifierType? ContextIdentifierType { get; set; }
       
        /// <summary>
        /// Wartość identyfikatora kontekstu (dopasowanie po prefiksie). Wymagana razem z <see cref="ContextIdentifierType"/>.
        /// </summary>
        public string ContextIdentifierValue { get; set; }
    }
}
