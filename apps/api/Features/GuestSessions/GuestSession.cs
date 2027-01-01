namespace Porida.Api.Features.GuestSessions;

public class GuestSession
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public required DateTimeOffset ExpiresAt { get; set; }
}