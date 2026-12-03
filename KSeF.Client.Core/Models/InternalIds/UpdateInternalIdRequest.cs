namespace KSeF.Client.Core.Models.InternalIds
{
    /// <summary>
    /// Żądanie aktualizacji nazwy identyfikatora wewnętrznego (<c>POST /internal-ids/{internalId}</c>).
    /// </summary>
    public class UpdateInternalIdRequest
    {
        /// <summary>
        /// Nowa nazwa jednostki (1–256 znaków).
        /// </summary>
        public string Name { get; set; }
    }
}
