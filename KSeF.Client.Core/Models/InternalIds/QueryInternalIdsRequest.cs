namespace KSeF.Client.Core.Models.InternalIds
{
    /// <summary>
    /// Kryteria filtrowania listy identyfikatorów wewnętrznych (<c>POST /internal-ids/query</c>).
    /// </summary>
    public class QueryInternalIdsRequest
    {
        /// <summary>
        /// Identyfikator wewnętrzny.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Nazwa jednostki.
        /// </summary>
        public string Name { get; set; }
    }
}
