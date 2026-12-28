namespace Porida.Api.Features.TradingCalendar;

public class TradingSession
{
    public DateOnly SessionDate { get; init; }
    public DateTime ClosesAtUtc { get; init; }
}