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

public record PortfolioValuePointDto(
    DateOnly Date,
    decimal Value
);

public record SectorAllocationDto(
    string Category,
    decimal Value,
    decimal Weight
);

public record PortfolioSummaryDto(
    decimal? PortfolioValue,
    int PricedHoldingsCount,
    int HoldingsCount,
    LargestPositionDto? LargestPosition,
    ThirtyDayReturnDto? ThirtyDayReturn,
    double? AnnualizedVolatility,
    PortfolioValuePointDto[] ValueHistory,
    SectorAllocationDto[] SectorAllocation
);
