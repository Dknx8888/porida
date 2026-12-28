using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Porida.Api.Features.TradingSessions;

public sealed class AlpacaCalendarClient(
    HttpClient httpClient,
    IConfiguration configuration)
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<IReadOnlyList<AlpacaCalendarRow>> GetSessionsAsync(
        DateOnly start,
        DateOnly end,
        CancellationToken cancellationToken)
    {
        var startDate = start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var endDate = end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var path = $"v3/calendar/NYSE?start={startDate}&end={endDate}&timezone=UTC";

        var keyId = configuration["Alpaca:KeyId"]
                    ?? throw new InvalidOperationException("Alpaca:KeyId is missing.");
        var secretKey = configuration["Alpaca:SecretKey"]
                        ?? throw new InvalidOperationException("Alpaca:SecretKey is missing.");

        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("APCA-API-KEY-ID", keyId);
        request.Headers.Add("APCA-API-SECRET-KEY", secretKey);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AlpacaCalendarResponse>(
            cancellationToken: cancellationToken);

        return result?.Calendar ?? throw new InvalidOperationException("Alpaca returned no calendar array.");
    }
}

// Ignore the warning, Rider doesn't notice the indirect init through JSON deserialization, somehow
public sealed record AlpacaCalendarRow(
    [property: JsonPropertyName("date")] DateOnly Date,
    [property: JsonPropertyName("core_end")] DateTimeOffset CoreEnd
);

internal sealed record AlpacaCalendarResponse(
    [property: JsonPropertyName("calendar")] AlpacaCalendarRow[] Calendar
);