using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Porida.Api.Data;
using Porida.Api.Features.Holdings;

namespace Porida.Api.Features.Securities;

public static class SecurityEndpoints
{
    public static IEndpointRouteBuilder MapSecurityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/securities/search", 
                async Task<Results<Ok<SecurityDto[]>, NotFound>> (
                string? q,
                PoridaDbContext db,
                CancellationToken cancellationToken) =>
            {
                if (q is null || q.Trim().Length == 0) return TypedResults.Ok(Array.Empty<SecurityDto>());
                
                var search = q.Trim().ToUpperInvariant();
                var searchResults = await db.Securities
                    .Where(s => s.Ticker.Contains(search))
                    .OrderByDescending(s => s.Ticker == search)
                    .ThenByDescending(s => s.Ticker.StartsWith(search))
                    .ThenBy(s => s.Ticker)
                    .Take(10)
                    .Select(s => new SecurityDto(
                        s.Ticker,
                        s.Name))
                    .ToArrayAsync(cancellationToken);

                return TypedResults.Ok(searchResults);

            })
            .WithName("SearchSecurities");

        return endpoints;
    }
}