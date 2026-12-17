namespace Porida.Api.Features.TradingSessions;

public class TradingSession
{
    public DateOnly SessionDate { get; init; }
    public DateTime ClosesAtUtc { get; init; }
}