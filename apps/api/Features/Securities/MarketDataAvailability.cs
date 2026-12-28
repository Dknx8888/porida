namespace Porida.Api.Features.Securities;

public static class MarketDataAvailability
{
    // Alpaca's free SIP feed requires a 15-minute delay, and +1 just in case.
    private static readonly TimeSpan Delay = TimeSpan.FromMinutes(16);

    public static DateTime GetCutoffUtc()
    {
        return DateTime.UtcNow - Delay;
    }
}