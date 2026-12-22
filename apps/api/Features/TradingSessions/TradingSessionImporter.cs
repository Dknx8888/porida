using Microsoft.EntityFrameworkCore;
using Porida.Api.Data;

namespace Porida.Api.Features.TradingSessions;

public class TradingSessionImporter(
    AlpacaCalendarClient calendarClient,
    PoridaDbContext dbContext
    )
{
    public async Task ImportAsync(
        DateOnly start,
        DateOnly end,
        CancellationToken cancellationToken)
    {
        var rows = await calendarClient.GetSessionsAsync(start, end, cancellationToken);

        var sessions = rows
            .Select(row => new TradingSession
            {
                SessionDate = row.Date,
                ClosesAtUtc = row.CoreEnd.UtcDateTime
            })
            .ToList();
        
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        foreach (var session in sessions.OrderBy(s => s.SessionDate))
        {
            await dbContext.Database.ExecuteSqlAsync(
                $"""
                 INSERT INTO public.trading_session (session_date, closes_at_utc)
                 VALUES ({session.SessionDate}, {session.ClosesAtUtc})
                 ON CONFLICT (session_date) DO UPDATE
                 SET closes_at_utc = EXCLUDED.closes_at_utc
                 """,
                cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
    }
}