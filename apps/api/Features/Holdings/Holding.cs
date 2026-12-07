namespace Porida.Api.Features.Holdings;

public class Holding
{
    public Guid Id { get; set; }
    
    public Guid PortfolioId { get; set; }
    
    public Guid SecurityId { get; set; }

    public required decimal Shares { get; set; }
}