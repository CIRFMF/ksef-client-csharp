using System;
using System.Collections.Generic;

namespace KSeF.Client.Core.Models.InternalIds
{
    /// <summary>
    /// Odpowiedź <c>POST /internal-ids/query</c>.
    /// </summary>
    public class QueryInternalIdsResponse
    {
        /// <summary>
        /// Lista identyfikatorów wewnętrznych.
        /// </summary>
        public ICollection<InternalId> InternalIds { get; set; }

        /// <summary>
        /// Token służący do pobrania kolejnej strony wyników. Pusty, gdy nie ma kolejnych stron.
        /// </summary>
        public string ContinuationToken { get; set; }
    }

    /// <summary>
    /// Identyfikator wewnętrzny.
    /// </summary>
    public class InternalId
    {
        /// <summary>
        /// Wartość identyfikatora.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Nazwa jednostki.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Data utworzenia identyfikatora w systemie.
        /// </summary>
        public DateTimeOffset DateCreated { get; set; }
    }
}
