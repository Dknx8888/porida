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
        
        var marketTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        var cutoff = MarketDataAvailability.GetCutoffUtc();
        var cutoffDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(cutoff, marketTimeZone));
        var endDate = end >= cutoffDate
            ? cutoff.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture)
            : end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        
        var encodedTicker = Uri.EscapeDataString(ticker);
        var path = 
            $"v2/stocks/{encodedTicker}/bars?timeframe=1Day&start={startDate}&end={endDate}&adjustment={adjustment}&feed=sip";
        
        var keyId = configuration["Alpaca:KeyId"]
                    ?? throw new InvalidOperationException("Alpaca:KeyId is missing.");
        var secretKey = configuration["Alpaca:SecretKey"]
                        ?? throw new InvalidOperationException("Alpaca:SecretKey is missing.");
        
        var bars = new List<AlpacaDailyBarRow>();
        string? nextPageToken = null;
        
        do
        {
            // Alpaca's response has page tokens because Alpaca shows history in chunks (pages) hence pagination
            var requestPath = string.IsNullOrEmpty(nextPageToken)
                ? path
                : $"{path}&page_token={Uri.EscapeDataString(nextPageToken)}";
            
            using var request = new HttpRequestMessage(HttpMethod.Get, requestPath);
            request.Headers.Add("APCA-API-KEY-ID", keyId);
            request.Headers.Add("APCA-API-SECRET-KEY", secretKey);
            
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content
                    .ReadAsStringAsync(cancellationToken);

                await Console.Error.WriteLineAsync(error);
                response.EnsureSuccessStatusCode();
            }
        
            var result = await response.Content.ReadFromJsonAsync<AlpacaDailyBarResponse>(cancellationToken);

            if (result?.DailyBars is null)
            {
                throw new InvalidOperationException("Alpaca returned no daily bars.");
            }
            
            bars.AddRange(result.DailyBars);
            nextPageToken = result.NextPageToken;
            
        } while (!string.IsNullOrEmpty(nextPageToken));

        return bars;
    }
}

// Ignore the warning, Rider doesn't notice the indirect init through JSON deserialization, somehow
public sealed record AlpacaDailyBarRow(
    [property: JsonPropertyName("t")] DateTimeOffset Timestamp,
    [property: JsonPropertyName("c")] decimal Close
);

internal sealed record AlpacaDailyBarResponse(
    [property: JsonPropertyName("bars")] AlpacaDailyBarRow[] DailyBars,
    [property: JsonPropertyName("next_page_token")] string? NextPageToken // for pagination
);