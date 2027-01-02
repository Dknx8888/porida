using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Porida.Api.Features.Health;
using Porida.Api.Features.Portfolios;
using Porida.Api.Features.Holdings;
using Porida.Api.Features.Securities;
using Porida.Api.Features.GuestSessions;
using Microsoft.EntityFrameworkCore;
using Porida.Api.Data;
using Porida.Api.Features.TradingCalendar;

var builder = WebApplication.CreateBuilder(args);
    
var guestSessionLifetimeHours =
    builder.Configuration.GetValue<int>("GuestSessions:LifetimeHours");

if (guestSessionLifetimeHours <= 0)
{
    throw new InvalidOperationException(
        "GuestSessions:LifetimeHours must be positive.");
}

var guestSessionLifetime = TimeSpan.FromHours(guestSessionLifetimeHours);

builder.Services.AddOpenApi();
builder.Services.AddValidation();

builder.Services.AddScoped<GuestSessionCookieEvents>();
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "porida.guest";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = guestSessionLifetime;
        // Don't want to have inconsistencies between authentication ticket expiration
        // and guest session expiration, we need both to be fixed at 24 hours
        options.SlidingExpiration = false;
        options.EventsType = typeof(GuestSessionCookieEvents);
    });
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

var connectionString = builder.Configuration.GetConnectionString("Porida")
    ?? throw new InvalidOperationException(
        "Connection string 'Porida' is not configured.");

builder.Services.AddDbContext<PoridaDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddHttpClient<AlpacaCalendarClient>(client =>
{
    client.BaseAddress = new Uri("https://paper-api.alpaca.markets/");
});

builder.Services.AddScoped<TradingCalendarImporter>();

builder.Services.AddHttpClient<AlpacaMarketDataClient>(client =>
{
    client.BaseAddress = new Uri("https://data.alpaca.markets/");
});

builder.Services.AddScoped<DailyPriceImporter>();
builder.Services.AddScoped<SecurityPriceHistoryService>();

builder.Services.AddHostedService<SecurityPriceRefreshWorker>();

builder.Services.AddMemoryCache();

var app = builder.Build();

// Imports data and validates the inputs
var importCommand = app.Configuration["import"];

if (importCommand is not null)
{
    if (importCommand is not ("trading-calendar" or "daily-prices"))
    {
        Console.Error.WriteLine($"Unknown import command: {importCommand}");
        Environment.ExitCode = 1;
        return;
    }

    const string format = "yyyy-MM-dd";
    var culture = CultureInfo.InvariantCulture;

    if (!DateOnly.TryParseExact(app.Configuration["start"], format, culture,
            DateTimeStyles.None, out var start) ||
        !DateOnly.TryParseExact(app.Configuration["end"], format, culture,
            DateTimeStyles.None, out var end) ||
        start > end)
    {
        Console.Error.WriteLine(
            "Supply --start=yyyy-MM-dd and --end=yyyy-MM-dd, with start on or before end.");
        Environment.ExitCode = 1;
        return;
    }

    // The importer runs outside an HTTP request, so a scope needs to manually be created here
    await using var scope = app.Services.CreateAsyncScope();

    switch (importCommand)
    {
        case "trading-calendar":
        {
            var importer = scope.ServiceProvider
                .GetRequiredService<TradingCalendarImporter>();

            await importer.ImportAsync(start, end, CancellationToken.None);

            Console.WriteLine("Trading sessions imported.");
            break;
        }

        case "daily-prices":
        {
            var ticker = app.Configuration["ticker"];

            if (string.IsNullOrWhiteSpace(ticker))
            {
                Console.Error.WriteLine("Supply --ticker=SYMBOL.");
                Environment.ExitCode = 1;
                return;
            }

            ticker = ticker.Trim().ToUpperInvariant();

            var importer = scope.ServiceProvider
                .GetRequiredService<DailyPriceImporter>();

            await importer.ImportAsync(ticker, start, end, CancellationToken.None);

            Console.WriteLine("Daily prices imported.");
            break;
        }
    }

    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

// I know that ASP.NET Core Minimal APIs can register these middleware components automatically
app.UseAuthentication();
app.UseAuthorization();

// Health check endpoint
app.MapGet("/api/health", () => TypedResults.Ok(new HealthDto("ok")))
    .WithName("GetHealth")
    .AllowAnonymous();

/////////////////////////////// GUEST SESSIONS ///////////////////////////////
app.MapPost("/api/guest-sessions", async (
    HttpContext httpContext,
    PoridaDbContext db,
    CancellationToken cancellationToken) =>
    {
        if (httpContext.User.Identity?.IsAuthenticated == true) return TypedResults.NoContent();

        var guestSession = new GuestSession
        {
            ExpiresAt = DateTimeOffset.UtcNow.Add(guestSessionLifetime)
        };

        db.GuestSessions.Add(guestSession);
        await db.SaveChangesAsync(cancellationToken);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, guestSession.Id.ToString())
        };
        
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = guestSession.ExpiresAt,
            AllowRefresh = false
        };

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);

        return TypedResults.NoContent();
    })
.WithName("InitializeGuestSession")
.AllowAnonymous();

/////////////////////////////// PORTFOLIOS ///////////////////////////////
var portfolioRoutes = app.MapGroup("/api")
    .RequireAuthorization()
    .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized));

portfolioRoutes.MapGet("/portfolios",
    async (
        ClaimsPrincipal user,
        PoridaDbContext db,
        CancellationToken cancellationToken) =>
    {
        var portfolios = await OwnedPortfolios(db, user)
            .OrderByDescending(p => p.UpdatedAt)
            .Select(p => new PortfolioDto(
                p.Id,
                p.Name,
                p.CreatedAt,
                p.UpdatedAt))
            .ToListAsync(cancellationToken);

        return TypedResults.Ok(portfolios);
    })
.WithName("GetPortfolios");

portfolioRoutes.MapPost("/portfolios",
    async (
        ClaimsPrincipal user,
        CreatePortfolioRequest request,
        PoridaDbContext db,
        CancellationToken cancellationToken) =>
    {
        var portfolio = new Portfolio
        {
            GuestSessionId = user.GetRequiredGuestSessionId(),
            Name = request.Name.Trim()
        };

        db.Portfolios.Add(portfolio);
        await db.SaveChangesAsync(cancellationToken);

        var response = new PortfolioDto(
            portfolio.Id,
            portfolio.Name,
            portfolio.CreatedAt,
            portfolio.UpdatedAt);

        return TypedResults.Created(
            uri: (string?)null,
            value: response);
    })
.WithName("CreatePortfolio");

portfolioRoutes.MapGet("/portfolios/{id:guid}",
    async Task<Results<Ok<PortfolioDto>, NotFound>> (
        ClaimsPrincipal user,
        Guid id,
        PoridaDbContext db,
        CancellationToken cancellationToken) =>
    {
        var selectedPortfolio = await OwnedPortfolios(db, user)
            .Where(p => p.Id == id)
            .Select(p => new PortfolioDto(
                p.Id,
                p.Name,
                p.CreatedAt,
                p.UpdatedAt))
            .SingleOrDefaultAsync(cancellationToken);
        if (selectedPortfolio is null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(selectedPortfolio);
    })
.WithName("GetPortfolio");

portfolioRoutes.MapPatch("/portfolios/{id:guid}",
    async Task<Results<Ok<PortfolioDto>, NotFound>> (
        ClaimsPrincipal user,
        Guid id,
        PoridaDbContext db,
        CancellationToken cancellationToken,
        RenamePortfolioRequest request) =>
    {
        var portfolio = await OwnedPortfolios(db, user)
            .SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (portfolio is null) return TypedResults.NotFound();

        portfolio.Name = request.Name.Trim();
        portfolio.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        var response = new PortfolioDto(
            portfolio.Id,
            portfolio.Name,
            portfolio.CreatedAt,
            portfolio.UpdatedAt);

        return TypedResults.Ok(response);
    })
.WithName("UpdatePortfolio");

portfolioRoutes.MapDelete("/portfolios/{id:guid}",
    async Task<Results<NoContent, NotFound>> (
        ClaimsPrincipal user,
        Guid id,
        PoridaDbContext db,
        CancellationToken cancellationToken) =>
    {
        var portfolio = await OwnedPortfolios(db, user)
            .SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (portfolio is null) return TypedResults.NotFound();

        db.Portfolios.Remove(portfolio);
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    })
.WithName("DeletePortfolio");

/////////////////////////////// HOLDINGS ///////////////////////////////
portfolioRoutes.MapGet("/portfolios/{id:guid}/holdings",
    async Task<Results<Ok<List<HoldingDto>>, NotFound>> (
        ClaimsPrincipal user,
        Guid id,
        PoridaDbContext db,
        CancellationToken cancellationToken) =>
    {
        var portfolioExists = await OwnedPortfolios(db, user)
            .AnyAsync(p => p.Id == id, cancellationToken);
        if (!portfolioExists) return TypedResults.NotFound();

        // Join/match the matching security to get its ticker and name
        var holdings = await db.Holdings
            .Where(h => h.PortfolioId == id)
            .Join(
                db.Securities,
                holding => holding.SecurityId,
                security => security.Id, // Matches holding.SecurityId == security.Id
                (holding, security) => new HoldingDto(
                    holding.Id,
                    holding.Shares,
                    new SecurityDto(security.Ticker, security.Name),
                    db.DailyPrices
                        .Where(dp => dp.SecurityId == security.Id)
                        .OrderByDescending(dp => dp.Date)
                        .Select(dp => new LatestPriceDto(dp.Date, dp.Close))
                        .FirstOrDefault()
                )
            )
            .ToListAsync(cancellationToken);

        return TypedResults.Ok(holdings);
    })
.WithName("GetHoldings");

portfolioRoutes.MapPost("/portfolios/{id:guid}/holdings",
    async Task<
            Results<Created<HoldingDto>,
            BadRequest<string>,
            Conflict<string>,
            NotFound,
            ProblemHttpResult>> (
        ClaimsPrincipal user,
        Guid id,
        CreateHoldingRequest request,
        PoridaDbContext db,
        SecurityPriceHistoryService historyService,
        CancellationToken cancellationToken) =>
    {
        if (request.Shares <= 0) return TypedResults.BadRequest("Shares must be higher than 0.");

        var portfolioExists = await OwnedPortfolios(db, user)
            .AnyAsync(p => p.Id == id, cancellationToken);
        if (!portfolioExists) return TypedResults.NotFound();

        var ticker = request.Ticker.Trim().ToUpperInvariant();
        var security = await db.Securities
            .SingleOrDefaultAsync(s => s.Ticker == ticker, cancellationToken);
        if (security is null) return TypedResults.NotFound();

        // There can only be one holding with the same security per portfolio
        var securityAlreadyExists = await db.Holdings
            .AnyAsync(h => h.SecurityId == security.Id && h.PortfolioId == id, cancellationToken);
        if (securityAlreadyExists) return TypedResults.Conflict("The portfolio already has this holding");

        // Alpaca API dies
        try
        {
            await historyService.EnsureHistoryAsync(security, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return TypedResults.Problem(
                title: "Market data is temporarily unavailable.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        var holding = new Holding
        {
            PortfolioId = id,
            SecurityId = security.Id,
            Shares = request.Shares
        };

        db.Holdings.Add(holding);
        await db.SaveChangesAsync(cancellationToken);

        var response = new HoldingDto(
            holding.Id,
            holding.Shares,
            new SecurityDto(
                security.Ticker,
                security.Name)
        );

        return TypedResults.Created(
            uri: (string?)null,
            value: response);
    })
.WithName("CreateHolding")
.ProducesProblem(StatusCodes.Status503ServiceUnavailable);

portfolioRoutes.MapPatch("/portfolios/{id:guid}/holdings/{holdingId:guid}",
    async Task<
            Results<NoContent,
            BadRequest<string>,
            NotFound>> (
        ClaimsPrincipal user,
        Guid id,
        Guid holdingId,
        PoridaDbContext db,
        CancellationToken cancellationToken,
        UpdateHoldingSharesRequest request) =>
    {
        if (request.Shares <= 0) return TypedResults.BadRequest("Shares must be higher than 0.");

        var holding = await OwnedHoldings(db, user, id)
            .SingleOrDefaultAsync(h => h.Id == holdingId, cancellationToken);
        if (holding is null) return TypedResults.NotFound();

        holding.Shares = request.Shares;
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    })
.WithName("UpdateHoldingShares");

portfolioRoutes.MapDelete("/portfolios/{id:guid}/holdings/{holdingId:guid}",
    async Task<Results<NoContent, NotFound>> (
        ClaimsPrincipal user,
        Guid id,
        Guid holdingId,
        PoridaDbContext db,
        CancellationToken cancellationToken) =>
    {
        var holding = await OwnedHoldings(db, user, id)
            .SingleOrDefaultAsync(h => h.Id == holdingId, cancellationToken);
        if (holding is null) return TypedResults.NotFound();

        db.Holdings.Remove(holding);
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    })
.WithName("DeleteHolding");

/////////////////////////////// SUMMARY ///////////////////////////////
portfolioRoutes.MapGet("/portfolios/{id:guid}/summary",
    async Task<Results<Ok<PortfolioSummaryDto>, NotFound>> (
        ClaimsPrincipal user,
        Guid id,
        PoridaDbContext db,
        CancellationToken cancellationToken) =>
    {
        var portfolioExists = await OwnedPortfolios(db, user)
            .AnyAsync(p => p.Id == id, cancellationToken);
        if (!portfolioExists) return TypedResults.NotFound();

        var holdings = await db.Holdings
            .Where(h => h.PortfolioId == id)
            .Join(
                db.Securities,
                h => h.SecurityId,
                s => s.Id,
                (h, s) => new
                {
                    h.Shares,
                    h.SecurityId,
                    s.Ticker,
                    s.Sector,
                    s.IsEtf,
                    LatestClose = db.DailyPrices
                        .Where(dp => dp.SecurityId == h.SecurityId)
                        .OrderByDescending(dp => dp.Date)
                        .Select(dp => (decimal?)dp.Close)
                        .FirstOrDefault()
                }
            )
            .ToListAsync(cancellationToken);

        // Portfolio value
        var holdingsCount = holdings.Count;
        var holdingsWithPrice =
            holdings.Where(h => h.LatestClose is not null).ToList();
        var pricedHoldingsCount = holdingsWithPrice.Count;
        var portfolioValue =
            pricedHoldingsCount == 0 ? null : holdingsWithPrice.Sum(h => h.Shares * h.LatestClose);

        // Get sector info
        SectorAllocationDto[] sectorAllocation = [];
        if (portfolioValue is { } pricedTotal and > 0)
        {
            sectorAllocation = holdingsWithPrice
                .GroupBy(h => h.IsEtf == true ? "ETFs" : h.Sector ?? "Unclassified")
                .Select(group =>
                {
                    var sectorValue = group.Sum(h => h.Shares * h.LatestClose.GetValueOrDefault());
                    var sectorWeight = sectorValue / pricedTotal;
                    var sectorLabel = group.Key;

                    return new SectorAllocationDto(
                        sectorLabel,
                        sectorValue,
                        sectorWeight);
                })
                .OrderByDescending(s => s.Weight)
                .ToArray();
        }

        // Largest pos
        // A missing price can change both the largest position and the portfolio total.
        var largestHolding =
            pricedHoldingsCount < holdingsCount || holdingsCount == 0 ? null :
            holdings.MaxBy(h => h.LatestClose * h.Shares);

        LargestPositionDto? largestPosition = null;

        if (largestHolding?.LatestClose is { } close &&
            portfolioValue is { } total and > 0)
        {
            var largestHoldingWeight = close * largestHolding.Shares / total;
            largestPosition = new LargestPositionDto(
                largestHolding.Ticker,
                largestHoldingWeight
            );
        }

        var cutoff = MarketDataAvailability.GetCutoffUtc();

        // 30-day return
        ThirtyDayReturnDto? thirtyDayReturn = null;

        var securityIds = holdings.Select(h => h.SecurityId).Distinct().ToArray();
        var securities = await db.DailyPrices
            .Where(dp => securityIds.Contains(dp.SecurityId))
            .Select(dp => new {dp.SecurityId, dp.Date, dp.AdjustedClose})
            .ToListAsync(cancellationToken);

        // `completePriceDays` has all of the portfolio's securities' closing price on a certain date.
        var completePriceDays = securities
            .GroupBy(dp => dp.Date)
            // Keeps only dates where every security in the portfolio has a price.
            .Where(group => group.Count() == securityIds.Length)
            .OrderByDescending(group => group.Key)
            .ToArray();

        var endDay = completePriceDays.FirstOrDefault();
        if (endDay is not null)
        {
            var cutOff = endDay.Key.AddDays(-30);
            var earliestStartDate = cutOff.AddDays(-7);
            var startDay = completePriceDays.FirstOrDefault(
                d => d.Key <= cutOff && d.Key >= earliestStartDate);
            if (startDay is not null)
            {
                var startValue = holdings
                    .Join(
                        startDay,
                        holding => holding.SecurityId,
                        price => price.SecurityId,
                        (holding, price) => holding.Shares * price.AdjustedClose
                    )
                    .Sum();

                var endValue = holdings
                    .Join(
                        endDay,
                        holding => holding.SecurityId,
                        price => price.SecurityId,
                        (holding, price) => holding.Shares * price.AdjustedClose
                    )
                    .Sum();

                if (startValue > 0)
                {
                    thirtyDayReturn = new ThirtyDayReturnDto(
                        (endValue - startValue) / startValue,
                        startValue,
                        endValue
                    );
                }
            }
        }

        // Annualized Volatility
        const int requiredSessions = 31;
        double? annualizedVolatility = null;
        PortfolioValuePointDto[] valueHistory = [];

        var expectedDates = await db.TradingSessions
            .Where(session => session.ClosesAtUtc <= cutoff)
            .OrderByDescending(session => session.SessionDate)
            .Take(requiredSessions)
            .Select(s => s.SessionDate)
            .ToArrayAsync(cancellationToken);

        Array.Reverse(expectedDates);

        var completeDates = completePriceDays
            .Select(day => day.Key)
            .ToHashSet();

        // Did the calendar give full 31 sessions && Can we value the portfolio on every one of those sessions
        var hasCompleteWindow = expectedDates.Length == requiredSessions && expectedDates.All(completeDates.Contains);

        if (hasCompleteWindow)
        {
            var pricesByDate = completePriceDays.ToDictionary(day => day.Key);

            valueHistory = expectedDates
                .Select(date =>
                {
                    var value = holdings.Join(
                        pricesByDate[date],
                        holding => holding.SecurityId,
                        price => price.SecurityId,
                        (holding, price) => holding.Shares * price.AdjustedClose
                    ).Sum();
                    return new PortfolioValuePointDto(date, value);
                })
                .ToArray();

            // r_t = (V_t - V_(t-1))/V_(t-1)
            var dailyReturns = valueHistory
                .Zip(
                    valueHistory.Skip(1),
                    (prev, curr) => (curr.Value - prev.Value) / prev.Value
                ).ToArray();

            var averageReturn =  dailyReturns.Average();

            var sumOfSquaredDifferences = dailyReturns.Sum(dailyReturn =>
            {
                var difference = dailyReturn - averageReturn;
                return difference * difference;
            });

            var dailyReturnsStd = Math.Sqrt((double)(sumOfSquaredDifferences / (dailyReturns.Length - 1)));
            annualizedVolatility = dailyReturnsStd * Math.Sqrt(252);
        }

        var response = new PortfolioSummaryDto(
            portfolioValue,
            pricedHoldingsCount,
            holdingsCount,
            largestPosition,
            thirtyDayReturn,
            annualizedVolatility,
            valueHistory,
            sectorAllocation
        );

        return TypedResults.Ok(response);
    })
.WithName("GetPortfolioSummary");

app.MapSecurityEndpoints();
app.Run();
return;

static IQueryable<Portfolio> OwnedPortfolios(PoridaDbContext db, ClaimsPrincipal user)
{
    var guestSessionId = user.GetRequiredGuestSessionId();
    return db.Portfolios.Where(p => p.GuestSessionId == guestSessionId);
}

static IQueryable<Holding> OwnedHoldings(PoridaDbContext db, ClaimsPrincipal user, Guid portfolioId)
{
    var portfolios = OwnedPortfolios(db, user);
    return db.Holdings.Where(h => h.PortfolioId == portfolioId &&
        portfolios.Any(p => p.Id == h.PortfolioId));
}
