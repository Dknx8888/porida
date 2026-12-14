namespace Porida.Api.Features.Portfolios;

public record PortfolioSummaryDto(
    decimal? PortfolioValue,
    int PricedHoldingsCount,
    int HoldingsCount
);
