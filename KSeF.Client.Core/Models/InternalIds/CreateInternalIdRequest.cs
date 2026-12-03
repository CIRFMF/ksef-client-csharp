namespace KSeF.Client.Core.Models.InternalIds
{
    /// <summary>
    /// Żądanie utworzenia identyfikatora wewnętrznego (<c>POST /internal-ids</c>).
    /// </summary>
    public class CreateInternalIdRequest
    {
        /// <summary>
        /// Identyfikator wewnętrzny w formacie <c>{nip}-{5_cyfr}</c>.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Nazwa jednostki (1–256 znaków).
        /// </summary>
        public string Name { get; set; }
    }
}
