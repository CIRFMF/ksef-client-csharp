namespace KSeF.Client.Core.Models.Authorization
{
    /// <summary>
    /// Informacje o limicie tokenów KSeF w bieżącym kontekście.
    /// Do limitu wliczają się tokeny w statusach <c>Active</c>, <c>NotYetActive</c>, <c>Pending</c> i <c>AwaitingApproval</c>.
    /// </summary>
    public class KsefTokenLimitsResponse
    {
        /// <summary>
        /// Liczba tokenów, które można jeszcze wygenerować w kontekście.
        /// </summary>
        public int Remaining { get; set; }

        /// <summary>
        /// Maksymalna liczba tokenów w kontekście.
        /// </summary>
        public int Limit { get; set; }
    }
}
