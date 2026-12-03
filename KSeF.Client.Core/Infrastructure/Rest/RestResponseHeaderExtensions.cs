using System;
using System.Globalization;

namespace KSeF.Client.Core.Infrastructure.Rest;

/// <summary>
/// Metody pomocnicze do odczytu typowanych wartości nagłówków z <see cref="RestResponse{T}"/>.
/// </summary>
public static class RestResponseHeaderExtensions
{
    /// <summary>
    /// Zwraca pierwszą wartość nagłówka lub <c>null</c>, gdy nagłówka brak lub jest pusty.
    /// Porównanie nazw nagłówków nie uwzględnia wielkości liter.
    /// </summary>
    public static string GetHeaderOrNull<T>(this RestResponse<T> response, string headerName)
    {
        if (response is null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        if (string.IsNullOrWhiteSpace(headerName))
        {
            throw new ArgumentException("Nazwa nagłówka nie może być pusta.", nameof(headerName));
        }

        return response.TryGetHeaderSingle(headerName, out string value) ? value : null;
    }

    /// <summary>
    /// Zwraca wartość nagłówka jako <see cref="DateTimeOffset"/> lub <c>null</c>, gdy nagłówka brak
    /// albo jego wartości nie da się sparsować. Wartość bez strefy czasowej traktowana jest jako UTC.
    /// </summary>
    public static DateTimeOffset? GetDateTimeOffsetHeader<T>(this RestResponse<T> response, string headerName)
    {
        string value = response.GetHeaderOrNull(headerName);

        if (value is null)
        {
            return null;
        }

        return DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset parsed)
            ? parsed
            : null;
    }
}
