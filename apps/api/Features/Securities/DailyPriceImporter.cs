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
        var rows = await client.GetDailyBarsAsync(
            ticker, start, end, "all",cancellationToken);
        
        var sessions = rows
            .Select(row => new DailyPrice
            {
                
            })
            .ToList();
    }
}