namespace Porida.Api.Features.Securities;

public class DailyPrice
{
    public Guid SecurityId { get; init; }
    public DateOnly Date { get; init; }
    public decimal Close { get; init; }
    public decimal AdjustedClose { get; init; }
}