using Microsoft.EntityFrameworkCore;
using Porida.Api.Data;

namespace Porida.Api.Features.Securities;

// IServiceScopeFactory	creates scopes for accessing scoped services, such as PoridaDbContext
public sealed class SecurityPriceRefreshWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<SecurityPriceRefreshWorker> logger
    ) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer( TimeSpan.FromMinutes(30));

        do
        {
            try
            {
                await RefreshAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Historical price refresh failed.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        // Make worker access to the full db by creating the DbContext scope
        await using var scope = scopeFactory.CreateAsyncScope();

        var db = scope.ServiceProvider.GetRequiredService<PoridaDbContext>();

        var securities = await db.Securities
            .Where(s => db.Holdings.Any(h => h.SecurityId == s.Id))
            .AsNoTracking() // no modifications
            .ToListAsync(cancellationToken);
        
        foreach (var security in securities)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await using var securityScope = scopeFactory.CreateAsyncScope();

                var historyService = securityScope.ServiceProvider.GetRequiredService<SecurityPriceHistoryService>();
                await historyService.EnsureHistoryAsync(security, cancellationToken);
            }
            catch (Exception ex)
                when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Could not refresh historical prices for {Ticker}.", security.Ticker);
            }
        }
    }
}