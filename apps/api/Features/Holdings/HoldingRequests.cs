using System.ComponentModel.DataAnnotations;

namespace Porida.Api.Features.Holdings;

public class CreateHoldingRequest
{
    [Required(ErrorMessage = "Ticker must not be empty.")]
    public string Ticker { get; init; } = string.Empty;
    
    public decimal Shares { get; init; }
}

public class UpdateHoldingSharesRequest
{
    public decimal Shares { get; init; }
}