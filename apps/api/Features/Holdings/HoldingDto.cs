namespace Porida.Api.Features.Holdings;

// We don't need PortfolioId and SecurityId for the front-end, the back-end already has them for use in Holding.cs
// Instead we need Ticker and Name from Security here to display, for example,
// VOO · Vanguard S&P 500 ETF · 12.5 shares.

// On the portfolio page, each row represents a holding in that portfolio.
// Remember, holdings can have the same security.
// Retirement might hold 12.5 shares of VOO, while Brokerage holds 3 shares of VOO.

public record SecurityDto(
    string Ticker,
    string Name
);

public record HoldingDto(
    Guid Id,
    decimal Shares,
    SecurityDto Security,
    LatestPriceDto? LatestPrice = null
);

public record LatestPriceDto(
    DateOnly Date,
    decimal Close
);