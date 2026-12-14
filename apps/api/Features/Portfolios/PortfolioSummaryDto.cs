namespace Porida.Api.Features.Portfolios;

public record LargestPositionDto(
    string Ticker,
    decimal Weight
);

public record PortfolioSummaryDto(
    decimal? PortfolioValue,
    int PricedHoldingsCount,
    int HoldingsCount,
    LargestPositionDto? LargestPosition
);
