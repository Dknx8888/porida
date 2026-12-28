using System.Globalization;
using System.Text.Json.Serialization;

namespace Porida.Api.Features.Securities;

public sealed class AlpacaMarketDataClient(
    HttpClient httpClient,
    IConfiguration configuration)
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<IReadOnlyList<AlpacaDailyBarRow>> GetDailyBarsAsync(
        string ticker,
        DateOnly start,
        DateOnly end,
        string adjustment,
        CancellationToken cancellationToken
    )
    {
        var startDate = start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var endDate = end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var encodedTicker = Uri.EscapeDataString(ticker);
        var path = $"v2/stocks/{encodedTicker}/bars?timeframe=1Day&start={startDate}&end={endDate}&adjustment={adjustment}&feed=sip";
        
        var keyId = configuration["Alpaca:KeyId"]
                    ?? throw new InvalidOperationException("Alpaca:KeyId is missing.");
        var secretKey = configuration["Alpaca:SecretKey"]
                        ?? throw new InvalidOperationException("Alpaca:SecretKey is missing.");
        
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("APCA-API-KEY-ID", keyId);
        request.Headers.Add("APCA-API-SECRET-KEY", secretKey);
        
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var result = await response.Content.ReadFromJsonAsync<AlpacaDailyBarResponse>(cancellationToken);

        return result?.DailyBars ?? throw new InvalidOperationException("Alpaca returned no daily bars.");
    }
}

// Ignore the warning, Rider doesn't notice the indirect init through JSON deserialization, somehow
public sealed record AlpacaDailyBarRow(
    [property: JsonPropertyName("t")] DateTimeOffset Timestamp,
    [property: JsonPropertyName("c")] decimal Close
);

internal sealed record AlpacaDailyBarResponse(
    [property: JsonPropertyName("bars")] AlpacaDailyBarRow[] DailyBars
);