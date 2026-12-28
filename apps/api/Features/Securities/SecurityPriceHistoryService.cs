using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Porida.Api.Data;
using Porida.Api.Features.TradingCalendar;

namespace Porida.Api.Features.Securities;

// This is to determine when and what historical data needs 
// Yes, this and DailyPriceImporter look kinda similar but this one checks
// AFTER the request to check if Alpaca is giving expected data,
// while the other one is before, checking against the db to see if import is necessary
public class SecurityPriceHistoryService(
    DailyPriceImporter priceImporter,
    TradingCalendarImporter calendarImporter,
    PoridaDbContext dbContext,
    IMemoryCache cache)
{
    public async Task EnsureHistoryAsync(
        Security security,
        CancellationToken cancellationToken)
    {
        var marketTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        var end = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTime.UtcNow, marketTimeZone));
        var start = end.AddDays(-59);
        var cutoff = MarketDataAvailability.GetCutoffUtc();

        var cacheKey = ("trading-calendar", start, end);
        
        if (!cache.TryGetValue(cacheKey, out _))
        {
            await calendarImporter.ImportAsync(start, end, cancellationToken);
            cache.Set(cacheKey, true, TimeSpan.FromHours(6));
        }
        
        var expectedDates = await dbContext.TradingSessions
            .Where(ts => ts.SessionDate >= start &&
                         ts.SessionDate <= end &&
                         ts.ClosesAtUtc <= cutoff)
            .Select(ts => ts.SessionDate)
            .ToListAsync(cancellationToken);
        
        var existingDates = await dbContext.DailyPrices
            .Where(dp =>  dp.SecurityId == security.Id &&
                          dp.Date >= start &&
                          dp.Date <= end)
            .Select(dp => dp.Date)
            .ToListAsync(cancellationToken);
        
        var missingDates = expectedDates.Except(existingDates).ToList();
        if (missingDates.Count > 0) await priceImporter.ImportAsync(security.Ticker, start, end, cancellationToken);
    }
}