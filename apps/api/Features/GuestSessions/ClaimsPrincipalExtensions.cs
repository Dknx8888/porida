using System.Security.Claims;

namespace Porida.Api.Features.GuestSessions;

public static class ClaimsPrincipalExtensions
{
    extension(ClaimsPrincipal principal)
    {
        public Guid? GuestSessionId
        {
            get
            {
                var claim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                return Guid.TryParse(claim, out var guestSessionId) ? guestSessionId : null;
            }
        }

        public Guid GetRequiredGuestSessionId()
        {
            return principal.GuestSessionId ?? throw new InvalidOperationException(
                "The authenticated principal has no valid guest session ID.");
        }
    }
}
