using Microsoft.EntityFrameworkCore;
using Porida.Api.Data;

namespace Porida.Api.Features.Securities;

public class DailyPriceImporter(
    AlpacaMarketDataClient client,
    PoridaDbContext dbContext)
{
    public async Task ImportAsync(
        string ticker,
        DateOnly start,
        DateOnly end,
        CancellationToken cancellationToken)
    {
        var cutoff = MarketDataAvailability.GetCutoffUtc();
        
        var rawBars = await client.GetDailyBarsAsync(
            ticker, start, end, "raw", cancellationToken);

        var adjustedBars = await client.GetDailyBarsAsync(
            ticker, start, end, "all", cancellationToken);

        var security = await dbContext.Securities
            .Where(s => s.Ticker == ticker)
            .SingleOrDefaultAsync(cancellationToken);
        
        if (security is null) throw new InvalidOperationException($"Security {ticker} not found.");
        var marketTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        
        var adjustedCloses = adjustedBars
            .ToDictionary(bar => bar.Timestamp, bar => bar.Close);
        
        // In case both raw price and adjusted price are not available but the trading session is there
        // ts.ClosesAtUtc <= cutoff ensures that the trading session has already ended.
        var expectedDates = await dbContext.TradingSessions
            .Where(ts => ts.SessionDate >= start && ts.SessionDate <= end && ts.ClosesAtUtc <= cutoff)
            .Select(ts => ts.SessionDate)
            .ToListAsync(cancellationToken);
        
        var prices = rawBars
            .Select(bar =>
            {
                if (!adjustedCloses.TryGetValue(bar.Timestamp, out var adjustedClose))
                {
                    throw new InvalidOperationException($"Missing adjusted price for {ticker} at {bar.Timestamp}.");
                }
                return new DailyPrice
                {
                    SecurityId = security.Id,
                    Date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(bar.Timestamp, marketTimeZone).DateTime),
                    Close = bar.Close,
                    AdjustedClose = adjustedClose
                };
            })
            .ToList();

        var importedDates = prices.Select(p => p.Date);
        // Which completed trading sessions are missing price data?
        var missingDates = expectedDates.Except(importedDates).ToList();
        
        if (missingDates.Count > 0)
        {
            await Console.Error.WriteLineAsync($"Missing prices for {ticker}: {string.Join(", ", missingDates)}");
        }
        
        var completedDates = expectedDates.ToHashSet();
        var pricesToImport = prices
            .Where(p => completedDates.Contains(p.Date))
            .ToList();
        // Which retrieved prices do not correspond to known, completed trading sessions?
        var excludedDates = importedDates.Except(expectedDates).ToList();
        
        if (excludedDates.Count > 0)
        {
            await Console.Error.WriteLineAsync($"Excluded prices for {ticker}: {string.Join(", ", excludedDates)}");
        }
            
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        foreach (var price in pricesToImport)
        {
            await dbContext.Database.ExecuteSqlAsync(
                $"""
                 INSERT INTO public.daily_price (security_id, date, close, adjusted_close)
                 VALUES ({price.SecurityId}, {price.Date}, {price.Close}, {price.AdjustedClose})
                 ON CONFLICT (security_id, date)
                 DO UPDATE SET
                     close = EXCLUDED.close,
                     adjusted_close = EXCLUDED.adjusted_close
                 """,
                cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
    }
}