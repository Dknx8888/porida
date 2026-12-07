namespace Porida.Api.Features.Securities;

public class Security
{
    public Guid Id { get; set; }
    
    public required string Ticker { get; set; }
    
    public required string Name { get; set; }
    
    public string? Sector { get; set; }
    
    public required string Currency { get; set; }
    
    public bool IsEtf { get; set; }
}