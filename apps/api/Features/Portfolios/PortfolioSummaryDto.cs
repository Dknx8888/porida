namespace Porida.Api.Features.Portfolios;

public record LargestPositionDto(
    string Ticker,
    decimal Weight
);

public record ThirtyDayReturnDto(
    decimal Rate,
    decimal StartValue,
    decimal EndValue
);

public record PortfolioSummaryDto(
    decimal? PortfolioValue,
    int PricedHoldingsCount,
    int HoldingsCount,
    LargestPositionDto? LargestPosition,
    ThirtyDayReturnDto? ThirtyDayReturn,
    double? AnnualizedVolatility
);
